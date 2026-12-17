#If NET
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using DevExpress.Data.Utils;
using DevExpress.DXperience.Demos;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Checkpointing;

namespace DevExpress.AI.Demos.Agents.WorkflowVisualization {
    // The demo's ERP system: purchase requests, the manager's inbox, and the workflow checkpoints.
    // The data is kept in a file, so a request that waits for an answer goes on after an application restart.
    public sealed class PurchaseRequestStore : ICheckpointStore<JsonElement> {
        static readonly JsonSerializerOptions FileOptions = new JsonSerializerOptions { WriteIndented = false };
        // The requests made before the demo end with PR-0141.
        const int LastHistoryRequestNumber = 141;
        readonly object sync = new object();
        readonly string path;
        readonly StoreData data;

        sealed class StoreData {
            public int LastRequestNumber { get; set; } = LastHistoryRequestNumber;
            public List<PurchaseRequestRecord> Requests { get; set; } = new List<PurchaseRequestRecord>();
            public Dictionary<string, CheckpointEntry> Checkpoints { get; set; } = new Dictionary<string, CheckpointEntry>();
        }

        sealed class CheckpointEntry {
            public string CheckpointId { get; set; }
            public JsonElement Value { get; set; }
        }

        PurchaseRequestStore(string path) {
            this.path = path;
            data = Load(path) ?? CreateData();
            RemoveStaleData();
        }

        public static PurchaseRequestStore Default { get; } = new PurchaseRequestStore(GetDefaultPath());

        // Without access to the folder, the requests are kept until the application closes.
        static string GetDefaultPath() {
            string folder = SafeEnvironment.LocalApplicationData;
            return string.IsNullOrEmpty(folder) ? null : Path.Combine(folder, "DevExpress", "AIMainDemo", "WorkflowVisualization.json");
        }

        // Raised on any thread when a request changes.
        public event EventHandler Changed;

        int responses;

        // True while the chat gets a response: another request cannot be opened until the response ends.
        public bool IsResponding {
            get {
                lock(sync)
                    return responses > 0;
            }
        }

        // PurchaseAssistant calls these at the start and at the end of every chat response.
        public void BeginResponse() {
            lock(sync)
                responses++;
            RaiseChanged();
        }

        public void EndResponse() {
            lock(sync)
                responses--;
            RaiseChanged();
        }

        // True when the demo has created requests, so Reset has something to remove.
        public bool HasDemoRequests {
            get {
                lock(sync)
                    return data.LastRequestNumber != LastHistoryRequestNumber;
            }
        }

        public IReadOnlyList<PurchaseRequestRecord> GetRequests() {
            lock(sync)
                return data.Requests.Select(request => request.Clone()).ToArray();
        }

        public PurchaseRequestRecord Find(string id) {
            if(id == null)
                return null;
            lock(sync)
                return data.Requests.FirstOrDefault(request => request.Id == id)?.Clone();
        }

        // The workflow creates the record in its first step, so the record's run is running from the start.
        public string CreateRequest() {
            string id;
            lock(sync) {
                data.LastRequestNumber++;
                id = "PR-" + data.LastRequestNumber.ToString("0000");
                data.Requests.Add(new PurchaseRequestRecord {
                    Id = id,
                    RequestedBy = PurchaseCatalog.Requester,
                    Date = TutorialConstants.Today,
                    Status = PurchaseRequestStatus.Draft,
                    LiveState = WorkflowLiveState.Running,
                });
                SaveUnsafe();
            }
            RaiseChanged();
            return id;
        }

        public void Update(string id, Action<PurchaseRequestRecord> update) {
            lock(sync) {
                PurchaseRequestRecord request = data.Requests.FirstOrDefault(item => item.Id == id);
                if(request == null)
                    return;
                update(request);
                SaveUnsafe();
            }
            RaiseChanged();
        }

        // The simulated manager answers every request whose reply is due. Returns true when a reply arrived.
        public bool DeliverDueReplies(DateTime utcNow) {
            bool delivered = false;
            lock(sync) {
                foreach(PurchaseRequestRecord request in data.Requests) {
                    if(!request.IsWaitingForManager || request.Approved != null || request.ReplyDueUtc > utcNow)
                        continue;
                    bool approved = (request.Total ?? 0) <= PurchaseCatalog.ManagerApprovesUpTo;
                    request.Approved = approved;
                    request.ManagerComment = approved ? PurchaseCatalog.ApprovedComment : PurchaseCatalog.RejectedComment;
                    request.Status = approved ? PurchaseRequestStatus.Approved : PurchaseRequestStatus.Rejected;
                    delivered = true;
                }
                if(delivered)
                    SaveUnsafe();
            }
            if(delivered)
                RaiseChanged();
            return delivered;
        }

        public bool HasPendingReplies() {
            lock(sync)
                return data.Requests.Any(request => request.IsWaitingForManager && request.Approved == null);
        }

        // Demo: the manager replies at once.
        public void ReplyNow(string id) {
            Update(id, record => {
                if(record.IsWaitingForManager && record.Approved == null)
                    record.ReplyDueUtc = DateTime.UtcNow;
            });
            DeliverDueReplies(DateTime.UtcNow);
        }

        // PurchaseRunTracking calls these when a run ends without waiting for an answer.
        // The run finished: the request does not need its workflow any more.
        public void EndRun(string id) {
            Update(id, RemoveWorkflowUnsafe);
        }

        // The run was stopped in the middle of a step or failed. It cannot go on, so the request is canceled.
        public void CancelRun(string id) {
            Update(id, CancelRunUnsafe);
        }

        void CancelRunUnsafe(PurchaseRequestRecord record) {
            RemoveWorkflowUnsafe(record);
            if(record.Status != PurchaseRequestStatus.Ordered)
                record.Status = PurchaseRequestStatus.Cancelled;
            // The request does not wait for the manager's reply any more.
            record.IsReplyApplied = true;
        }

        void RemoveWorkflowUnsafe(PurchaseRequestRecord record) {
            record.LiveState = WorkflowLiveState.None;
            record.ChatHistory = null;
            if(record.SessionId != null)
                data.Checkpoints.Remove(record.SessionId);
        }

        // Returns the demo to its first start: only the requests made before the demo, and no workflows.
        public void Reset() {
            lock(sync) {
                StoreData initial = CreateData();
                data.LastRequestNumber = initial.LastRequestNumber;
                data.Requests = initial.Requests;
                data.Checkpoints.Clear();
                SaveUnsafe();
            }
            RaiseChanged();
        }

        // Only the latest checkpoint of a session is kept: the workflow provider resumes only from the latest one.
        ValueTask<CheckpointInfo> ICheckpointStore<JsonElement>.CreateCheckpointAsync(string sessionId, JsonElement value, CheckpointInfo parent) {
            var checkpoint = new CheckpointInfo(sessionId, Guid.NewGuid().ToString("N"));
            lock(sync) {
                data.Checkpoints[sessionId] = new CheckpointEntry { CheckpointId = checkpoint.CheckpointId, Value = value.Clone() };
                PurchaseRequestRecord request = data.Requests.FirstOrDefault(item => item.SessionId == sessionId);
                if(request != null)
                    request.CheckpointSize = value.GetRawText().Length;
                SaveUnsafe();
            }
            RaiseChanged();
            return new ValueTask<CheckpointInfo>(checkpoint);
        }

        ValueTask<JsonElement> ICheckpointStore<JsonElement>.RetrieveCheckpointAsync(string sessionId, CheckpointInfo key) {
            lock(sync) {
                if(!data.Checkpoints.TryGetValue(sessionId, out CheckpointEntry entry) || entry.CheckpointId != key.CheckpointId)
                    throw new KeyNotFoundException("Checkpoint '" + key.CheckpointId + "' was not found.");
                return new ValueTask<JsonElement>(entry.Value);
            }
        }

        ValueTask<IEnumerable<CheckpointInfo>> ICheckpointStore<JsonElement>.RetrieveIndexAsync(string sessionId, CheckpointInfo withParent) {
            lock(sync) {
                IEnumerable<CheckpointInfo> index = data.Checkpoints.TryGetValue(sessionId, out CheckpointEntry entry)
                    ? new[] { new CheckpointInfo(sessionId, entry.CheckpointId) }
                    : Array.Empty<CheckpointInfo>();
                return new ValueTask<IEnumerable<CheckpointInfo>>(index);
            }
        }

        void RaiseChanged() => Changed?.Invoke(this, EventArgs.Empty);

        void SaveUnsafe() {
            if(path == null)
                return;
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, JsonSerializer.Serialize(data, FileOptions));
            }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) {
                // The demo goes on without the file: the requests are kept until the application closes.
            }
        }

        static StoreData Load(string path) {
            try {
                return path != null && File.Exists(path) ? JsonSerializer.Deserialize<StoreData>(File.ReadAllText(path), FileOptions) : null;
            }
            catch(Exception e) when(e is IOException || e is JsonException || e is UnauthorizedAccessException) {
                // A missing or damaged file: the demo starts with the initial requests.
                return null;
            }
        }

        // After a restart nothing runs. A run that was running when the application closed is canceled, as a stopped one;
        // a request that waits for an answer keeps its workflow and goes on when it is opened.
        void RemoveStaleData() {
            var sessions = new HashSet<string>();
            foreach(PurchaseRequestRecord request in data.Requests) {
                if(request.LiveState == WorkflowLiveState.Running)
                    CancelRunUnsafe(request);
                if(request.CanOpen && request.SessionId != null)
                    sessions.Add(request.SessionId);
            }
            foreach(string sessionId in data.Checkpoints.Keys.ToArray()) {
                if(!sessions.Contains(sessionId))
                    data.Checkpoints.Remove(sessionId);
            }
        }

        static StoreData CreateData() {
            var result = new StoreData();
            result.Requests.Add(CreateHistoryRecord("PR-0137", "Docking station", 4, 916m, "Mike Brown", new DateTime(2026, 10, 2), PurchaseRequestStatus.Ordered));
            result.Requests.Add(CreateHistoryRecord("PR-0138", "Standing desk", 2, 1180m, "Lena Ortiz", new DateTime(2026, 10, 6), PurchaseRequestStatus.Ordered));
            result.Requests.Add(CreateHistoryRecord("PR-0139", "27\" monitor", 6, 2340m, "Emily Carter", new DateTime(2026, 10, 9), PurchaseRequestStatus.Ordered));
            result.Requests.Add(CreateHistoryRecord("PR-0140", "Conference camera", 1, 1450m, "Tom Hale", new DateTime(2026, 10, 14), PurchaseRequestStatus.Cancelled));
            result.Requests.Add(CreateHistoryRecord("PR-0141", "Office chair", 8, 2800m, "Mike Brown", new DateTime(2026, 10, 21), PurchaseRequestStatus.Ordered));
            return result;
        }

        static PurchaseRequestRecord CreateHistoryRecord(string id, string item, int quantity, decimal total, string requestedBy, DateTime date, string status) =>
            new PurchaseRequestRecord { Id = id, Item = item, Quantity = quantity, Total = total, RequestedBy = requestedBy, Date = date, Status = status };
    }
}
#End If
