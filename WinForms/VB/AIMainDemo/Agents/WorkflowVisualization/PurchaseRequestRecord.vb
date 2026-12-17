#If NET
using System;
using System.Text.Json.Serialization;

namespace DevExpress.AI.Demos.Agents.WorkflowVisualization {
    public static class PurchaseRequestStatus {
        public const string Draft = "Draft";
        public const string InProgress = "In progress";
        public const string NeedsChanges = "Requires changes";
        public const string WaitingForApproval = "Waiting for approval";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Ordered = "Ordered";
        public const string Cancelled = "Canceled";
    }

    public enum WorkflowLiveState { None, Running, WaitingForInput }

    // A purchase request record of the ERP system. While the workflow waits for the employee or the manager,
    // the record also keeps the workflow: its chat history, which refers to the latest checkpoint.
    public sealed class PurchaseRequestRecord {
        public string Id { get; set; }
        public string Item { get; set; }
        public int? Quantity { get; set; }
        public decimal? Total { get; set; }
        public string RequestedBy { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }

        // The manager's inbox: when the reply is due, and the reply itself.
        public DateTime? ReplyDueUtc { get; set; }
        public bool? Approved { get; set; }
        public string ManagerComment { get; set; }
        public bool IsReplyApplied { get; set; }

        // The saved workflow of a request that waits for an answer.
        public string SessionId { get; set; }
        public DateTime? SavedAt { get; set; }
        public string ChatHistory { get; set; }
        public int CheckpointSize { get; set; }

        public WorkflowLiveState LiveState { get; set; }

        [JsonIgnore]
        public bool IsWaitingForManager {
            get { return ReplyDueUtc != null && !IsReplyApplied; }
        }

        [JsonIgnore]
        public bool HasManagerReply {
            get { return Approved != null && !IsReplyApplied; }
        }

        [JsonIgnore]
        public bool IsWaitingForEmployee {
            get { return LiveState == WorkflowLiveState.WaitingForInput || HasManagerReply; }
        }

        [JsonIgnore]
        public bool CanOpen {
            get {
                if(ChatHistory == null)
                    return false;
                return IsWaitingForManager || LiveState == WorkflowLiveState.WaitingForInput;
            }
        }

        public PurchaseRequestRecord Clone() => (PurchaseRequestRecord)MemberwiseClone();
    }
}
#End If
