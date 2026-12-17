#If NET
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using AGUI.Abstractions;
using DevExpress.AI.Demos.Models;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos.Agents.AGUIHITL {
    // Wraps the AG-UI client of the HITL demo. Converts the workflow's activity snapshots and custom events
    // into contents that the message template renders, and removes these contents from requests to the server.
    public class AGUIHITLClientSideChatClient : DelegatingChatClient {
        static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        public AGUIHITLClientSideChatClient(IChatClient innerClient) : base(innerClient) { }

        public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions options = null,
            CancellationToken cancellationToken = default) {
            return GetStreamingResponseAsync(messages, options, cancellationToken).ToChatResponseAsync(cancellationToken);
        }

        public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions options = null,
            CancellationToken cancellationToken = default) {
            var updates = base.GetStreamingResponseAsync(RemoveUIOnlyContents(messages), options, cancellationToken);
            return AGUIHITLChatResponseUpdateStream.Create((writer, token) => MapUpdatesAsync(writer, updates, token), cancellationToken);
        }

        static async Task MapUpdatesAsync(ChannelWriter<ChatResponseUpdate> writer, IAsyncEnumerable<ChatResponseUpdate> updates, CancellationToken cancellationToken) {
            var enumerator = updates.GetAsyncEnumerator(cancellationToken);
            try {
                while(await enumerator.MoveNextAsync().ConfigureAwait(false))
                    await writer.WriteAsync(MapUpdate(enumerator.Current), cancellationToken).ConfigureAwait(false);
            } finally {
                await enumerator.DisposeAsync().ConfigureAwait(false);
            }
        }

        static ChatResponseUpdate MapUpdate(ChatResponseUpdate update) {
            PurchaseOrderProcess process;
            var activitySnapshot = update.RawRepresentation as ActivitySnapshotEvent;
            if(activitySnapshot != null && TryReadProcess(activitySnapshot, out process))
                return CreateUpdate(update, new OrderProcessContent(process));

            PurchaseOrder purchaseOrder;
            var customEvent = update.RawRepresentation as CustomEvent;
            if(customEvent != null && IsPurchaseOrderResultEvent(customEvent) && TryReadIssuedPurchaseOrder(customEvent, out purchaseOrder))
                return CreateUpdate(update, new IssuedOrderContent(purchaseOrder));

            return update;
        }

        static ChatResponseUpdate CreateUpdate(ChatResponseUpdate source, AIContent content) {
            return new ChatResponseUpdate {
                Role = source.Role ?? ChatRole.Assistant,
                ConversationId = source.ConversationId,
                ResponseId = source.ResponseId,
                RawRepresentation = source.RawRepresentation,
                Contents = new List<AIContent> { content }
            };
        }

        static bool IsPurchaseOrderResultEvent(CustomEvent customEvent) {
            return string.Equals(customEvent.Name, AGUIHITLWorkflowMessages.PurchaseOrderIssuedEventName, StringComparison.Ordinal)
                || string.Equals(customEvent.Name, AGUIHITLWorkflowMessages.PurchaseOrderRejectedEventName, StringComparison.Ordinal);
        }

        static IEnumerable<ChatMessage> RemoveUIOnlyContents(IEnumerable<ChatMessage> messages) {
            var result = new List<ChatMessage>();
            foreach(var message in messages) {
                if(!message.Contents.Any(IsUIOnlyContent)) {
                    result.Add(message);
                    continue;
                }
                var contents = message.Contents.Where(content => !IsUIOnlyContent(content)).ToList();
                if(contents.Count == 0)
                    continue;
                result.Add(new ChatMessage(message.Role, contents) {
                    AuthorName = message.AuthorName,
                    MessageId = message.MessageId,
                    RawRepresentation = message.RawRepresentation,
                    AdditionalProperties = message.AdditionalProperties
                });
            }
            return result;
        }

        static bool IsUIOnlyContent(AIContent content) {
            return content is OrderProcessContent || content is IssuedOrderContent;
        }

        static bool TryReadProcess(ActivitySnapshotEvent activitySnapshot, out PurchaseOrderProcess process) {
            try {
                process = activitySnapshot.Content.Deserialize<PurchaseOrderProcess>(JsonOptions);
                return process != null;
            } catch(JsonException) {
                process = null;
                return false;
            }
        }

        static bool TryReadIssuedPurchaseOrder(CustomEvent customEvent, out PurchaseOrder purchaseOrder) {
            try {
                purchaseOrder = customEvent.Value?.Deserialize<PurchaseOrder>(JsonOptions);
                return purchaseOrder != null;
            } catch(JsonException) {
                purchaseOrder = null;
                return false;
            }
        }
    }
}
#End If
