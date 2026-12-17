#If NET
using System.Linq;
using DevExpress.AI.Demos.Agents.WorkflowVisualization;
using DevExpress.AIIntegration.Agents.Workflows;
using static DevExpress.AI.Demos.Agents.WorkflowVisualization.PurchaseApprovalWorkflow;

namespace DevExpress.AI.Demos {
    // How the purchase approval workflow looks in the chat: its steps and their texts.
    // The texts come from the step results, which the workflow returns as outputs.
    public static class PurchaseApprovalPresentation {
        public static WorkflowPresentation Steps { get; } = new WorkflowPresentation()
            .Step("Read the request", WorkflowStepKind.Agent,
                new[] { RegisterRequestId, ReadRequestId, CheckDetailsPortId, ConfirmRequestId }, DescribeReadRequest)
            .Step("Check budget and policy", WorkflowStepKind.Code,
                new[] { CheckBudgetId }, DescribeCheckBudget,
                isFailed: step => step.GetResult<PurchaseCase>(CheckBudgetId)?.Budget.IsOverBudget == true)
            .Step("Revise the request", WorkflowStepKind.Human,
                new[] { PrepareRevisionId, ApplyManagerCommentId, ReviseRequestPortId, ConfirmRevisionId }, DescribeReviseRequest,
                isLoopBack: true)
            .Step("Compare supplier offers", WorkflowStepKind.Agent,
                new[] { CollectQuotesId, RecommendSupplierId, ChooseSupplierPortId, ApplySupplierId }
                    .Concat(PurchaseCatalog.SupplierIds.Select(id => QuoteIdPrefix + id)).ToArray(), DescribeCompareOffers)
            .Step("Manager approval", WorkflowStepKind.Human,
                new[] { SendApprovalId, ManagerApprovalPortId, RecordApprovalId }, DescribeManagerApproval,
                isFailed: step => GetManagerDecision(step)?.Approved == false,
                isSkipped: IsApprovalNotNeeded)
            .Step("Create a purchase order", WorkflowStepKind.Code,
                new[] { CreateOrderId }, DescribeCreateOrder);

        static readonly string Limit = PurchaseFormat.Money(PurchaseCatalog.ApprovalLimit);

        public static string GetTitle(WorkflowRun run) {
            string requestId = GetRequestId(run);
            return requestId != null ? "Purchase request " + requestId : "Purchase request";
        }

        // The budget check says that the total is within the budget and under the approval limit.
        static bool IsApprovalNotNeeded(WorkflowDisplayStep step) {
            BudgetCheck budget = step.GetLatestResult<PurchaseCase>(CheckBudgetId)?.Budget;
            return budget != null && !budget.IsOverBudget && !budget.NeedsApproval;
        }

        public static PurchaseCase GetOrder(WorkflowRun run) =>
            WorkflowPresentation.GetLatestOutput<PurchaseCase>(run, CreateOrderId);

        public static bool IsWaitingForManager(WorkflowRun run) =>
            run.Status == WorkflowStatus.WaitingForInput && WorkflowPresentation.GetPendingPortId(run) == ManagerApprovalPortId;

        // The status of the run in the block header, and its CSS class.
        public static string GetStatus(WorkflowRun run, PurchaseRequestRecord record, out string css) {
            bool isCancelled = run.Steps.SelectMany(step => step.Executors).Any(executor => executor.Id == CancelRequestId);
            if(isCancelled || run.Status == WorkflowStatus.WaitingForInput && record?.Status == PurchaseRequestStatus.Cancelled) {
                css = "muted";
                return PurchaseRequestStatus.Cancelled;
            }
            switch(run.Status) {
                case WorkflowStatus.Completed:
                    css = "done";
                    return "Completed";
                case WorkflowStatus.Failed:
                    css = "failed";
                    return "Failed";
                case WorkflowStatus.WaitingForInput:
                    if(!IsWaitingForManager(run)) {
                        css = "input";
                        return "Requires your input";
                    }
                    bool hasManagerReply = record != null && record.HasManagerReply;
                    css = hasManagerReply ? "input" : "paused";
                    return hasManagerReply ? "Manager replied" : "Manager approval pending";
                default:
                    css = "running";
                    return "Running";
            }
        }

        static string GetSummary(PurchaseCase purchase) {
            PurchaseRequest request = purchase.Request;
            return request.Quantity + " × " + request.Item + " · " + PurchaseFormat.Money(request.UnitPrice) + " each · " + request.CostCenter +
                " · By " + PurchaseFormat.Date(request.NeededBy) + " · Confirmed by " + purchase.ConfirmedBy;
        }

        static void DescribeReadRequest(WorkflowDisplayStep step) {
            PurchaseCase confirmed = step.GetResult<PurchaseCase>(ConfirmRequestId);
            if(step.State == WorkflowStepState.Upcoming)
                step.Text = "AI agent turns your message into a structured request";
            else if(step.State == WorkflowStepState.Input)
                step.Text = "Review how the AI agent understood the request before the workflow continues.";
            else if(confirmed != null)
                step.Text = GetSummary(confirmed);
            else
                step.Text = "Reading your request…";
        }

        static void DescribeCheckBudget(WorkflowDisplayStep step) {
            PurchaseCase purchase = step.GetResult<PurchaseCase>(CheckBudgetId);
            if(step.State == WorkflowStepState.Upcoming) {
                step.Text = "ERP rules: budget, approved catalog, approval limit";
                return;
            }
            if(purchase == null) {
                step.Text = "Checking the budget, catalog, and approval limit…";
                return;
            }
            BudgetCheck budget = purchase.Budget;
            step.Lines.Add(budget.IsInCatalog
                ? new WorkflowStepLine("Item found in the approved catalog", WorkflowLineKind.Ok)
                : new WorkflowStepLine("Item is not in the approved catalog", WorkflowLineKind.Warning));
            if(budget.IsOverBudget) {
                step.Lines.Add(new WorkflowStepLine("Total " + PurchaseFormat.Money(budget.Total) + " is over the " + purchase.Request.CostCenter +
                    " budget (" + PurchaseFormat.Money(budget.Available) + " left)", WorkflowLineKind.Error));
                step.Badge = "Over budget";
                return;
            }
            step.Lines.Add(new WorkflowStepLine("Budget: " + PurchaseFormat.Money(budget.Total) + " of " + PurchaseFormat.Money(budget.Available) + " available", WorkflowLineKind.Ok));
            if(purchase.IsRevisedAfterRejection)
                step.Lines.Add(new WorkflowStepLine("Under " + Limit + ": no approval required this time", WorkflowLineKind.Ok));
            else if(budget.NeedsApproval)
                step.Lines.Add(new WorkflowStepLine("Over " + Limit + ": manager approval required", WorkflowLineKind.Warning));
            else
                step.Lines.Add(new WorkflowStepLine("Under " + Limit + ": no approval required", WorkflowLineKind.Ok));
        }

        static void DescribeReviseRequest(WorkflowDisplayStep step) {
            // After the manager's rejection, AI applies the comment; after a failed budget check, the employee changes the numbers.
            if(step.HasExecutor(ApplyManagerCommentId))
                step.Kind = WorkflowStepKind.Agent;
            PurchaseCase confirmed = step.GetResult<PurchaseCase>(ConfirmRevisionId);
            if(step.State == WorkflowStepState.Input) {
                RequestForm form = step.PendingRequest.Data?.As<RequestForm>();
                step.Text = form != null && form.Mode == RequestFormMode.Rejected
                    ? "The workflow looped back. AI agent applied the manager’s comment: quantity " + form.OriginalQuantity + " → " + form.Purchase.Request.Quantity + "."
                    : "The workflow looped back. Change the numbers to continue.";
            }
            else if(confirmed != null)
                step.Text = GetSummary(confirmed);
        }

        static void DescribeCompareOffers(WorkflowDisplayStep step) {
            PurchaseCase applied = step.GetResult<PurchaseCase>(ApplySupplierId);
            if(step.State == WorkflowStepState.Upcoming)
                step.Text = "Three suppliers are queried in parallel";
            else if(step.State == WorkflowStepState.Input)
                step.Text = "All quotes received. AI agent picked the best offer that arrives on time.";
            else if(applied != null)
                step.Text = applied.Supplier.Name + " · " + PurchaseFormat.Money(applied.Supplier.Total) + " · Delivery in " + applied.Supplier.DeliveryDays + " days";
            else {
                step.Text = "Requesting quotes from 3 suppliers in parallel…";
                foreach(string supplierId in PurchaseCatalog.SupplierIds) {
                    SupplierOffer offer = step.GetResult<SupplierOffer>(QuoteIdPrefix + supplierId);
                    step.SubSteps.Add(offer != null
                        ? new WorkflowSubStep(offer.Name, PurchaseFormat.Money(offer.UnitPrice) + " per unit · " + offer.DeliveryDays + " days", true)
                        : new WorkflowSubStep(PurchaseCatalog.GetSupplierName(supplierId), "Waiting for a quote…", false));
                }
            }
        }

        static ManagerDecision GetManagerDecision(WorkflowDisplayStep step) =>
            step.AnsweredRequests.Select(request => request.ResponseData?.As<ManagerDecision>()).LastOrDefault(decision => decision != null);

        static void DescribeManagerApproval(WorkflowDisplayStep step) {
            ManagerDecision decision = GetManagerDecision(step);
            if(step.State == WorkflowStepState.Skipped)
                step.Text = "Not required: the total is under " + Limit;
            else if(step.State == WorkflowStepState.Upcoming)
                step.Text = step.GetLatestResult<PurchaseCase>(CheckBudgetId)?.Budget.NeedsApproval == true
                    ? "Requires response from " + PurchaseCatalog.Manager + ", department manager"
                    : "Required for orders over " + Limit;
            else if(step.State == WorkflowStepState.Input) {
                // The manager's reply waits in the request record until the employee continues the workflow.
                PurchaseRequestRecord record = PurchaseRequestStore.Default.Find(GetRequestId(step.Run));
                if(record != null && record.HasManagerReply) {
                    step.Text = (record.Approved == true ? "Approved by " : "Rejected by ") + PurchaseCatalog.Manager + ": “" + record.ManagerComment + "” Continue the workflow.";
                    return;
                }
                // The workflow is saved and waits for the manager: nothing runs until the reply arrives.
                step.State = WorkflowStepState.Paused;
                step.Badge = "Waiting";
                step.Text = "Sent to " + PurchaseCatalog.Manager + " by email. The workflow is saved and suspended.";
            }
            else if(decision != null && decision.Approved)
                step.Text = "Approved by " + PurchaseCatalog.Manager + ": “" + decision.Comment + "”";
            else if(decision != null) {
                step.Badge = "Rejected";
                step.Text = "Rejected by " + PurchaseCatalog.Manager + ": “" + decision.Comment + "”";
            }
            else
                step.Text = "Sending the request to " + PurchaseCatalog.Manager + "…";
        }

        static void DescribeCreateOrder(WorkflowDisplayStep step) {
            PurchaseCase purchase = step.GetResult<PurchaseCase>(CreateOrderId);
            if(step.State == WorkflowStepState.Upcoming)
                step.Text = "Saves the PO and generates a PDF file";
            else if(purchase?.Order != null)
                step.Text = purchase.Order.Number + " sent to " + purchase.Order.Supplier;
            else
                step.Text = "Saving the purchase order and generating a PDF file…";
        }
    }
}
#End If
