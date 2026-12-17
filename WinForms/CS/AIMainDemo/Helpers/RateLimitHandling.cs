using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars.Ribbon;

namespace DevExpress.AI.Demos {
    //WA for https://github.com/Azure/azure-sdk-for-net/issues/45618
    class PromoteHttpStatusErrorsPipelineTransport : HttpClientPipelineTransport {
        protected override void OnReceivedResponse(PipelineMessage message, HttpResponseMessage httpResponse) {
            // 429 (Too Many Requests) is retried by RateLimitRetryPolicy
            if(!httpResponse.IsSuccessStatusCode && (int)httpResponse.StatusCode != 429)
                throw new HttpRequestException("HTTP request failed with status code: " + httpResponse.StatusCode);
            base.OnReceivedResponse(message, httpResponse);
        }
    }

    class RateLimitRetryPolicy : ClientRetryPolicy {
        sealed class TryCountKey { }
        sealed class AlreadyWaitedKey { }

        // Not async itself: the VB version of the demo cannot declare an Async Function that returns ValueTask
        protected override ValueTask<bool> ShouldRetryAsync(PipelineMessage message, Exception exception) {
            return new ValueTask<bool>(ShouldRetryCoreAsync(message, exception));
        }
        async Task<bool> ShouldRetryCoreAsync(PipelineMessage message, Exception exception) {
            if(!await base.ShouldRetryAsync(message, exception))
                return false;
            if(message.Response == null || message.Response.Status != 429)
                return true;
            // Waits here instead of the base WaitAsync so that the user can cancel the wait
            TimeSpan delay = base.GetNextDelay(message, NextTryCount(message));
            if(!await RateLimitMessage.TryWaitAsync(delay, message.CancellationToken))
                throw new OperationCanceledException("The request was canceled by the user.");
            message.SetProperty(typeof(AlreadyWaitedKey), true);
            return true;
        }
        protected override TimeSpan GetNextDelay(PipelineMessage message, int tryCount) {
            if(message.TryGetProperty(typeof(AlreadyWaitedKey), out object waited) && (bool)waited) {
                message.SetProperty(typeof(AlreadyWaitedKey), false);
                return TimeSpan.Zero;
            }
            return base.GetNextDelay(message, tryCount);
        }
        static int NextTryCount(PipelineMessage message) {
            int tryCount = message.TryGetProperty(typeof(TryCountKey), out object value) ? (int)value + 1 : 1;
            message.SetProperty(typeof(TryCountKey), tryCount);
            return tryCount;
        }
    }

    static class RateLimitMessage {
        static readonly List<TaskCompletionSource<bool>> pendingRequests = new List<TaskCompletionSource<bool>>();
        static RibbonMessageArgs message;
        static DateTime retryTime;

        public static RibbonForm Owner { get; set; }

        public static async Task<bool> TryWaitAsync(TimeSpan delay, CancellationToken cancellationToken) {
            var owner = Owner;
            var request = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            if(owner == null || !TryInvoke(owner, () => AddRequest(owner, request, DateTime.UtcNow + delay))) {
                await Task.Delay(delay, cancellationToken);
                return true;
            }
            try {
                var delayTask = Task.Delay(delay, cancellationToken);
                if(await Task.WhenAny(request.Task, delayTask) == request.Task)
                    return request.Task.Result;
                await delayTask;
                return true;
            }
            finally {
                TryInvoke(owner, () => RemoveRequest(owner, request));
            }
        }
        static bool TryInvoke(Form owner, Action action) {
            if(owner.IsDisposed || !owner.IsHandleCreated)
                return false;
            if(!owner.InvokeRequired) {
                action();
                return true;
            }
            try {
                owner.BeginInvoke(action);
                return true;
            }
            catch(InvalidOperationException) {
                return false;
            }
        }
        static void AddRequest(RibbonForm owner, TaskCompletionSource<bool> request, DateTime requestRetryTime) {
            pendingRequests.Add(request);
            if(IsShown(owner) && requestRetryTime <= retryTime.AddSeconds(1))
                return;
            retryTime = requestRetryTime;
            Show(owner);
        }
        static void RemoveRequest(RibbonForm owner, TaskCompletionSource<bool> request) {
            pendingRequests.Remove(request);
            if(pendingRequests.Count == 0)
                Close(owner);
        }
        // The close button removes the message from the ribbon, and the requests keep waiting
        static bool IsShown(RibbonForm owner) {
            return message != null && owner.Ribbon.Messages.ContainsKey(message);
        }
        static void Show(RibbonForm owner) {
            Close(owner);
            var ribbon = owner.Ribbon;
            int seconds = Math.Max(1, (int)Math.Ceiling((retryTime - DateTime.UtcNow).TotalSeconds));
            string retryIn = seconds == 1 ? "in 1 second" : $"in {seconds} seconds";
            var shownMessage = frmMain.CreateRibbonMessage(
                $"You have reached the demo request limit. Your request will be retried automatically {retryIn}. <href=cancel>Cancel request</href>",
                "svgimages/icon%20builder/security_warningcircled1.svg", MessageBoxIcon.Error);
            message = shownMessage;
            ribbon.ShowMessage(shownMessage);
            var textItem = ribbon.Messages[shownMessage].TextItem;
            textItem.AllowHtmlText = DevExpress.Utils.DefaultBoolean.True;
            textItem.HyperlinkClick += (s, e) => CancelRequests(owner);
        }
        static void Close(RibbonForm owner) {
            if(IsShown(owner))
                owner.Ribbon.CloseMessage(message, DialogResult.None);
            message = null;
        }
        static void CancelRequests(RibbonForm owner) {
            foreach(var request in pendingRequests.ToArray())
                request.TrySetResult(false);
            pendingRequests.Clear();
            Close(owner);
        }
    }
}
