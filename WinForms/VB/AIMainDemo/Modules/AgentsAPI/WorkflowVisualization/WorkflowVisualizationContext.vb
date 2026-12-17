#If NET
using System;
using DevExpress.AI.Demos.Agents.WorkflowVisualization;

namespace DevExpress.AI.Demos {
    // The module's state that the chat templates show, and the module commands that the templates call.
    // Templates run on the WebView thread; the module runs the commands on its own thread.
    public interface IWorkflowVisualizationHost {
        void SendRequest(string text);
        void StartAnotherRequest();
        void OpenRequest(string requestId);
        void OnChatCleared();
        void ResetDemoData();
    }

    public sealed class WorkflowVisualizationContext {
        readonly IWorkflowVisualizationHost host;

        public WorkflowVisualizationContext(IWorkflowVisualizationHost host, PurchaseRequestStore store) {
            this.host = host;
            Store = store;
        }

        public PurchaseRequestStore Store { get; }

        // The request that was restored into the chat, and the time its workflow was saved.
        public string RestoredRequestId { get; private set; }
        public DateTime? RestoredSavedAt { get; private set; }

        // Raised on any thread when the templates must render again: a request changed, or a second passed.
        public event EventHandler Changed;

        public void RaiseChanged() => Changed?.Invoke(this, EventArgs.Empty);

        public void SetRestored(string requestId, DateTime? savedAt) {
            RestoredRequestId = requestId;
            RestoredSavedAt = savedAt;
            RaiseChanged();
        }

        public void ClearRestored() {
            if(RestoredRequestId == null)
                return;
            RestoredRequestId = null;
            RestoredSavedAt = null;
            RaiseChanged();
        }

        public void SendRequest(string text) => host.SendRequest(text);
        public void StartAnotherRequest() => host.StartAnotherRequest();
        public void OpenRequest(string requestId) => host.OpenRequest(requestId);
        public void OnChatCleared() => host.OnChatCleared();
        public void ResetDemoData() => host.ResetDemoData();

        public static string FormatSize(int size) => (size / 1024.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " KB";
    }
}
#End If
