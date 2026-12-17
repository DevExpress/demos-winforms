#If NET
using DevExpress.AIIntegration.Agents.Workflows;

namespace DevExpress.AI.Demos.Agents.WorkflowVisualization {
    // Keeps each request record in step with its run: the grid shows whether the run is running or waits for the employee,
    // and the record keeps the saved workflow only while the run waits for an answer.
    // The workflow provider calls Apply on every run snapshot (WorkflowResponseProviderOptions.RunUpdated), on the workflow thread.
    public static class PurchaseRunTracking {
        public static void Apply(PurchaseRequestStore store, WorkflowRunUpdatedArgs args) {
            PurchaseRequestRecord record = store.Find(PurchaseApprovalWorkflow.GetRequestId(args.Run));
            if(record == null)
                return;
            if(!args.IsFinal) {
                // The run changes many times while it runs: the record changes only once.
                if(record.LiveState != WorkflowLiveState.Running || record.SessionId != args.SessionId) {
                    store.Update(record.Id, item => {
                        item.LiveState = WorkflowLiveState.Running;
                        item.SessionId = args.SessionId;
                    });
                }
                return;
            }
            switch(args.Run.Status) {
                case WorkflowStatus.WaitingForInput:
                    // A run that waits for the manager is shown by the manager's inbox, not as waiting for the employee.
                    store.Update(record.Id, item => item.LiveState = item.IsWaitingForManager ? WorkflowLiveState.None : WorkflowLiveState.WaitingForInput);
                    break;
                case WorkflowStatus.Completed:
                    store.EndRun(record.Id);
                    break;
                default:
                    // The response ended in the middle of a step (the employee stopped it), or a step failed.
                    store.CancelRun(record.Id);
                    break;
            }
        }
    }
}
#End If
