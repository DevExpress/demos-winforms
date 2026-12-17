#If NET
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using DevExpress.AI.Demos.Agents.WorkflowVisualization;
using DevExpress.AIIntegration.Agents.Workflows;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.Skins;
#End If
Namespace DevExpress.AI.Demos

#If NET
        , IWorkflowVisualizationHost
#End If
    Public Partial Class WorkflowVisualizationModule
        Inherits AITutorialControl

#If NET
        public const string ServiceKey = nameof(WorkflowVisualizationModule);

        readonly PurchaseRequestStore store = PurchaseRequestStore.Default;
        readonly WorkflowVisualizationContext state;
        readonly List<PurchaseRequestRecord> rows = new List<PurchaseRequestRecord>();
        string currentRequestId;

        public WorkflowVisualizationModule() {
            InitializeComponent();
            state = new WorkflowVisualizationContext(this, store);
            UpdatePanelBackColor();

            aiChatControl.ChatResponseProviderServiceKey = ServiceKey;
            aiChatControl.SetMessageContentTemplate(message => builder => {
                builder.OpenComponent<PurchaseMessageTemplate>(0);
                builder.AddAttribute(1, nameof(PurchaseMessageTemplate.Message), message);
                builder.AddAttribute(2, nameof(PurchaseMessageTemplate.State), state);
                builder.CloseComponent();
            });
            aiChatControl.SetEmptyMessageAreaTemplate(builder => {
                builder.OpenComponent<PurchaseStartView>(0);
                builder.AddAttribute(1, nameof(PurchaseStartView.State), state);
                builder.CloseComponent();
            });
            aiChatControl.ResponseReceived += OnResponseReceived;

            gridControl.DataSource = rows;
            store.Changed += OnStoreChanged;
            RefreshRequests();
            gridView.BestFitColumns();
            replyTimer.Start();
        }

        protected override void Dispose(bool disposing) {
            if(disposing) {
                store.Changed -= OnStoreChanged;
                replyTimer.Stop();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override AIIntegration.WinForms.Chat.AIChatControl ChatControl => aiChatControl;

        protected override void OnLookAndFeelChanged() {
            base.OnLookAndFeelChanged();
            UpdatePanelBackColor();
        }

        void UpdatePanelBackColor() {
            Color color = CommonSkins.GetSkin(LookAndFeel).TranslateColor(SystemColors.Window);
            panelControl1.BackColor = color;
            chatPanel.BackColor = color;
        }

#Region "Commands of the chat templates"
        // The templates call these methods on the WebView thread.
        public void SendRequest(string text) {
            RunOnUIThread(async () => await aiChatControl.SendMessageAsync(text));
        }

        // The empty chat shows the start view, and the start view reports the cleared chat (OnChatCleared).
        public void StartAnotherRequest() {
            RunOnUIThread(aiChatControl.ClearMessages);
        }

        // Loads the request's chat history into the chat. The run snapshot in the history refers to the stored checkpoint,
        // so the workflow continues from the step where it stopped, also after an application restart.
        // The restored run waits for its answer as before: the employee continues it with the card's button.
        // A request cannot be opened while the chat gets a response: loading a history would stop the run in the middle of a step.
        public void OpenRequest(string requestId) {
            RunOnUIThread(() => {
                PurchaseRequestRecord record = store.Find(requestId);
                if(record == null || !record.CanOpen || store.IsResponding)
                    return;
                currentRequestId = requestId;
                aiChatControl.LoadMessages(PurchaseChatHistory.Load(record.ChatHistory));
                state.SetRestored(requestId, record.SavedAt);
                RefreshRequests();
            });
        }

        // Returns the demo to its first start: the requests made before the demo, and no workflows.
        // The link is on the start view, so the chat is empty already.
        public void ResetDemoData() {
            RunOnUIThread(() => {
                if(store.IsResponding)
                    return;
                store.Reset();
            });
        }

        public void OnChatCleared() {
            RunOnUIThread(() => {
                currentRequestId = null;
                state.ClearRestored();
                RefreshRequests();
            });
        }
#End Region

        void RunOnUIThread(Action action) {
            if(IsDisposed)
                return;
            if(InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        // A request that waits for an answer keeps its chat history in its record, so it can be opened again later.
        // PurchaseRunTracking removes the saved workflow when the run ends in another way.
        void OnResponseReceived(object sender, AIChatControlResponseReceivedEventArgs e) {
            List<BlazorChatMessage> messages = aiChatControl.SaveMessages().ToList();
            WorkflowRun run = PurchaseChatHistory.GetLatestRun(messages);
            string requestId = run != null ? PurchaseApprovalWorkflow.GetRequestId(run) : null;
            if(requestId == null)
                return;
            currentRequestId = requestId;
            if(run.Status == WorkflowStatus.WaitingForInput) {
                string history = PurchaseChatHistory.Save(messages);
                store.Update(requestId, record => {
                    record.ChatHistory = history;
                    record.SavedAt = DateTime.Now;
                });
            }
            // A canceled request leaves the chat: the chat shows the sample requests again.
            else if(run.Status == WorkflowStatus.Completed && store.Find(requestId)?.Status == PurchaseRequestStatus.Cancelled)
                StartAnotherRequest();
            RefreshRequests();
        }

        void OnStoreChanged(object sender, EventArgs e) {
            RunOnUIThread(RefreshRequests);
            state.RaiseChanged();
        }

        void OnReplyTimerTick(object sender, EventArgs e) {
            // A delivered reply changes the store, and the store's Changed event updates the grid and the chat.
            if(store.DeliverDueReplies(DateTime.UtcNow))
                return;
            // The other replies are still pending: their countdowns go on.
            if(store.HasPendingReplies()) {
                gridControl.Invalidate();
                state.RaiseChanged();
            }
        }
#End If
    End Class
End Namespace
