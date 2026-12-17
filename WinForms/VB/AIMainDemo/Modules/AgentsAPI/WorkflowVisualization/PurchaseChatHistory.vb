#If NET
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using DevExpress.AIIntegration.Agents.Workflows;
using DevExpress.AIIntegration.Blazor.Chat;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos {
    // Saves the chat of a request in its record and restores it.
    // The run snapshots are stored with the messages, so the restored chat shows the run as it was, and the workflow continues from its checkpoint.
    public static class PurchaseChatHistory {
        static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

        static JsonSerializerOptions CreateJsonOptions() {
            var options = new JsonSerializerOptions(AIJsonUtilities.DefaultOptions) { WriteIndented = false };
            options.AddWorkflowContentTypes();
            return options;
        }

        public static WorkflowRun GetRun(BlazorChatMessage message) =>
            message.Contents.OfType<WorkflowRunContent>().LastOrDefault()?.Run;

        public static WorkflowRun GetLatestRun(IEnumerable<BlazorChatMessage> messages) =>
            messages.Select(GetRun).LastOrDefault(run => run != null);

        // The whole chat: the conversation before the request, the run with the answers to its questions, and the questions after it.
        public static string Save(IEnumerable<BlazorChatMessage> messages) {
            var history = new List<ChatMessage>();
            foreach(BlazorChatMessage message in messages) {
                if(message.Role == ChatMessageRole.User)
                    history.Add(new ChatMessage(ChatRole.User, CompactContents(message.Contents)));
                else if(message.Role == ChatMessageRole.Assistant)
                    history.Add(new ChatMessage(ChatRole.Assistant, CompactContents(message.Contents)));
            }
            return JsonSerializer.Serialize(history, JsonOptions);
        }

        public static List<BlazorChatMessage> Load(string json) {
            List<ChatMessage> history = JsonSerializer.Deserialize<List<ChatMessage>>(json, JsonOptions) ?? new List<ChatMessage>();
            var result = new List<BlazorChatMessage>();
            foreach(ChatMessage message in history) {
                var restored = new BlazorChatMessage(message.Role, message.Contents.ToList());
                // An answer to a workflow question has no text: the run shows the answer.
                if(message.Role == ChatRole.User && string.IsNullOrEmpty(message.Text))
                    restored.Visible = false;
                result.Add(restored);
            }
            return result;
        }

        // A streamed message holds a run snapshot for every update and its text in pieces: the record keeps the latest snapshot and the whole text.
        static List<AIContent> CompactContents(IReadOnlyList<AIContent> contents) {
            var result = new List<AIContent>();
            WorkflowRunContent latestSnapshot = contents.OfType<WorkflowRunContent>().LastOrDefault();
            foreach(AIContent content in contents) {
                if(content is WorkflowRunContent && content != latestSnapshot)
                    continue;
                if(IsPlainText(content) && result.Count > 0 && IsPlainText(result[result.Count - 1]))
                    result[result.Count - 1] = new TextContent(((TextContent)result[result.Count - 1]).Text + ((TextContent)content).Text);
                else
                    result.Add(content);
            }
            return result;
        }

        static bool IsPlainText(AIContent content) =>
            content is TextContent text && text.Annotations == null && text.AdditionalProperties == null;
    }
}
#End If
