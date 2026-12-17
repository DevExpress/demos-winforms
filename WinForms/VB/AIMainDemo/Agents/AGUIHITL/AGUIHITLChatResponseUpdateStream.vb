#If NET
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos.Agents.AGUIHITL {
    // Produces a stream of chat response updates from a method that writes them to a channel.
    static class AGUIHITLChatResponseUpdateStream {
        public static async IAsyncEnumerable<ChatResponseUpdate> Create(
            Func<ChannelWriter<ChatResponseUpdate>, CancellationToken, Task> produceAsync,
            [EnumeratorCancellation] CancellationToken cancellationToken = default) {
            using(var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)) {
                var channel = Channel.CreateBounded<ChatResponseUpdate>(new BoundedChannelOptions(16) {
                    SingleWriter = true,
                    SingleReader = true,
                    FullMode = BoundedChannelFullMode.Wait
                });
                Task produceTask = ProduceAsync(channel.Writer, produceAsync, linkedCts.Token);
                try {
                    await foreach(var update in channel.Reader.ReadAllAsync(linkedCts.Token).ConfigureAwait(false))
                        yield return update;
                } finally {
                    // Stops the producer if the reader quits early. ProduceAsync never throws, so awaiting it is safe.
                    linkedCts.Cancel();
                    await produceTask.ConfigureAwait(false);
                }
            }
        }

        public static async Task WriteAllAsync(
            ChannelWriter<ChatResponseUpdate> writer,
            IAsyncEnumerable<ChatResponseUpdate> updates,
            CancellationToken cancellationToken) {
            var enumerator = updates.GetAsyncEnumerator(cancellationToken);
            try {
                while(await enumerator.MoveNextAsync().ConfigureAwait(false))
                    await writer.WriteAsync(enumerator.Current, cancellationToken).ConfigureAwait(false);
            } finally {
                await enumerator.DisposeAsync().ConfigureAwait(false);
            }
        }

        static async Task ProduceAsync(
            ChannelWriter<ChatResponseUpdate> writer,
            Func<ChannelWriter<ChatResponseUpdate>, CancellationToken, Task> produceAsync,
            CancellationToken cancellationToken) {
            Exception exception = null;
            try {
                await produceAsync(writer, cancellationToken).ConfigureAwait(false);
            } catch(Exception ex) {
                exception = ex;
            }
            writer.Complete(exception);
        }
    }
}
#End If
