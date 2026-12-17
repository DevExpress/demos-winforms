#If NET
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevExpress.AIIntegration.Agents.Workflows;
using DevExpress.DXperience.Demos;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos.Agents.WorkflowVisualization {
    /// <summary>
    /// Read the request (AI) ─► Check the request details (employee) ─► Check budget and policy (code)
    ///   over budget ─► Revise the request (employee) ─► Check budget and policy again
    ///   within budget, no supplier yet ─► Compare supplier offers: 3 quotes in parallel (code), recommendation (AI), choice (employee)
    ///       ─► Check budget and policy again with the supplier's price
    ///   over $5,000 ─► Manager approval: the workflow is saved and waits for the manager's reply
    ///       approved ─► Create purchase order (code)
    ///       rejected ─► AI applies the manager's comment ─► Revise the request ─► Check budget and policy again
    ///   under $5,000 ─► Create purchase order (code)
    /// </summary>
    public static class PurchaseApprovalWorkflow {
        public const string RegisterRequestId = "RegisterRequest";
        public const string ReadRequestId = "ReadRequest";
        public const string CheckDetailsPortId = "CheckRequestDetails";
        public const string ConfirmRequestId = "ConfirmRequest";
        public const string CancelRequestId = "CancelRequest";
        public const string CheckBudgetId = "CheckBudgetAndPolicy";
        public const string PrepareRevisionId = "PrepareRevision";
        public const string ReviseRequestPortId = "ReviseRequest";
        public const string ConfirmRevisionId = "ConfirmRevision";
        public const string QuoteIdPrefix = "Quote_";
        public const string CollectQuotesId = "CollectQuotes";
        public const string RecommendSupplierId = "RecommendSupplier";
        public const string ChooseSupplierPortId = "ChooseSupplier";
        public const string ApplySupplierId = "ApplySupplier";
        public const string SendApprovalId = "SendApprovalRequest";
        public const string ManagerApprovalPortId = "ManagerApproval";
        public const string RecordApprovalId = "RecordApproval";
        public const string ApplyManagerCommentId = "ApplyManagerComment";
        public const string CreateOrderId = "CreatePurchaseOrder";

        // The demo manager replies after this time. The workflow does not wait: it is saved, and nothing runs until the reply.
        public static readonly TimeSpan ManagerReplyDelay = TimeSpan.FromSeconds(30);

        const string StateScope = "PurchaseApproval";
        const string PurchaseStateKey = "Purchase";

        // The executors keep their data in the workflow state or in messages, not in fields,
        // so the workflow can run several requests at the same time (InProcessExecution.Concurrent).
        // Executor IDs must not change: a stored checkpoint fits only a workflow with the same executors.
        public static Workflow Create(IChatClient chatClient, PurchaseRequestStore store) {
            var registerRequest = new RegisterRequestExecutor(store);
            var readRequest = new ReadRequestExecutor(chatClient, store);
            RequestPort checkDetails = RequestPort.Create<RequestForm, RequestFormAnswer>(CheckDetailsPortId);
            var confirmRequest = new ConfirmRequestExecutor(ConfirmRequestId, store);
            var cancelRequest = new CancelRequestExecutor(store);
            var checkBudget = new CheckBudgetExecutor();
            var prepareRevision = new PrepareRevisionExecutor(store);
            RequestPort reviseRequest = RequestPort.Create<RequestForm, RequestFormAnswer>(ReviseRequestPortId);
            var confirmRevision = new ConfirmRequestExecutor(ConfirmRevisionId, store);
            var quotes = new List<ExecutorBinding>();
            for(int i = 0; i < PurchaseCatalog.SupplierIds.Count; i++)
                quotes.Add(new SupplierQuoteExecutor(PurchaseCatalog.SupplierIds[i], TimeSpan.FromMilliseconds(700 + 450 * i)));
            var collectQuotes = new CollectQuotesExecutor();
            var recommendSupplier = new RecommendSupplierExecutor(chatClient);
            RequestPort chooseSupplier = RequestPort.Create<SupplierChoiceRequest, SupplierChoiceAnswer>(ChooseSupplierPortId);
            var applySupplier = new ApplySupplierExecutor(store);
            var sendApproval = new SendApprovalExecutor(store);
            // The manager answers outside the chat. Until then, the request record keeps the saved workflow.
            RequestPort managerApproval = RequestPort.Create<ManagerApprovalRequest, ManagerDecision>(ManagerApprovalPortId);
            var recordApproval = new RecordApprovalExecutor(store);
            var applyManagerComment = new ApplyManagerCommentExecutor(chatClient, store);
            var createOrder = new CreateOrderExecutor(store);

            // The results the chat shows are workflow outputs: unlike executor results, they are saved with the chat history,
            // so a restored chat shows the steps as they were. Only the executors whose results the chat shows give outputs.
            var outputs = new List<ExecutorBinding> { registerRequest, confirmRequest, checkBudget, confirmRevision, applySupplier, createOrder };
            outputs.AddRange(quotes);

            return new WorkflowBuilder(registerRequest)
                .AddEdge(registerRequest, readRequest)
                .AddEdge(readRequest, checkDetails)
                .AddSwitch(checkDetails, choices => choices
                    .AddCase<RequestFormAnswer>(answer => answer != null && answer.Confirmed, new ExecutorBinding[] { confirmRequest })
                    .WithDefault(new ExecutorBinding[] { cancelRequest }))
                .AddEdge(confirmRequest, checkBudget)
                .AddSwitch(checkBudget, choices => choices
                    .AddCase<PurchaseCase>(purchase => purchase != null && purchase.Budget.IsOverBudget, new ExecutorBinding[] { prepareRevision })
                    // Three suppliers are queried in parallel. The next step starts when all quotes arrive.
                    .AddCase<PurchaseCase>(purchase => purchase != null && purchase.Supplier == null, quotes.ToArray())
                    .AddCase<PurchaseCase>(purchase => purchase != null && purchase.Budget.NeedsApproval && !purchase.IsRevisedAfterRejection, new ExecutorBinding[] { sendApproval })
                    .WithDefault(new ExecutorBinding[] { createOrder }))
                // The workflow loops back: the employee revises the request, and the budget check runs again.
                .AddEdge(prepareRevision, reviseRequest)
                .AddSwitch(reviseRequest, choices => choices
                    .AddCase<RequestFormAnswer>(answer => answer != null && answer.Confirmed, new ExecutorBinding[] { confirmRevision })
                    .WithDefault(new ExecutorBinding[] { cancelRequest }))
                .AddEdge(confirmRevision, checkBudget)
                .AddFanInBarrierEdge(quotes, collectQuotes)
                .AddEdge(collectQuotes, recommendSupplier)
                .AddEdge(recommendSupplier, chooseSupplier)
                .AddEdge(chooseSupplier, applySupplier)
                // The supplier's price changes the total, so the budget check runs again with the actual price.
                .AddEdge(applySupplier, checkBudget)
                .AddEdge(sendApproval, managerApproval)
                .AddSwitch(managerApproval, choices => choices
                    .AddCase<ManagerDecision>(decision => decision != null && decision.Approved, new ExecutorBinding[] { recordApproval })
                    .WithDefault(new ExecutorBinding[] { applyManagerComment }))
                .AddEdge(recordApproval, createOrder)
                .AddEdge(applyManagerComment, reviseRequest)
                .WithOutputFrom(outputs.ToArray())
                .WithName("Purchase approval")
                .WithDescription("Turns a purchase request into a purchase order.")
                .Build();
        }

        internal static ValueTask SavePurchaseAsync(IWorkflowContext context, PurchaseCase purchase, CancellationToken cancellationToken) =>
            context.QueueStateUpdateAsync(PurchaseStateKey, purchase, scopeName: StateScope, cancellationToken: cancellationToken);

        internal static async ValueTask<PurchaseCase> ReadPurchaseAsync(IWorkflowContext context, CancellationToken cancellationToken) {
            PurchaseCase purchase = await context.ReadStateAsync<PurchaseCase>(PurchaseStateKey, scopeName: StateScope, cancellationToken: cancellationToken);
            if(purchase == null)
                throw new InvalidOperationException("The purchase request is missing.");
            return purchase.Clone();
        }

        // The request of a run: the first step registers the request and returns it as its output.
        public static string GetRequestId(WorkflowRun run) =>
            run.Outputs.FirstOrDefault(output => output.ExecutorId == RegisterRequestId && output.Data != null)?.Data.As<PurchaseCase>()?.RequestId;

        internal static string GetToday() => TutorialConstants.Today.ToString("yyyy-MM-dd (dddd)", CultureInfo.InvariantCulture);
    }

    // Creates the request record. The record gets its ID before AI reads the message, so the chat shows the ID at once.
    sealed class RegisterRequestExecutor : Executor<string, PurchaseCase> {
        readonly PurchaseRequestStore store;

        public RegisterRequestExecutor(PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.RegisterRequestId, declareCrossRunShareable: true) {
            this.store = store;
        }

        public override async ValueTask<PurchaseCase> HandleAsync(string message, IWorkflowContext context, CancellationToken cancellationToken = default) {
            var purchase = new PurchaseCase { RequestId = store.CreateRequest(), Text = message };
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, purchase, cancellationToken);
            return purchase;
        }
    }

    // AI reads the conversation: the employee may describe the request in several messages.
    // The prices come from the approved catalog, not from the AI model.
    sealed class ReadRequestExecutor : Executor<PurchaseCase, RequestForm> {
        readonly IChatClient chatClient;
        readonly PurchaseRequestStore store;

        public ReadRequestExecutor(IChatClient chatClient, PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.ReadRequestId, declareCrossRunShareable: true) {
            this.chatClient = chatClient;
            this.store = store;
        }

        public override async ValueTask<RequestForm> HandleAsync(PurchaseCase purchase, IWorkflowContext context, CancellationToken cancellationToken = default) {
            var messages = new List<ChatMessage> {
                new ChatMessage(ChatRole.System,
                    "You read a purchase request from a conversation of an employee and an assistant. " +
                    "Today is " + PurchaseApprovalWorkflow.GetToday() + ". " +
                    "Fill the fields from what the employee asked for. Do not invent details the conversation does not have."),
                new ChatMessage(ChatRole.User, purchase.Text),
            };
            ChatResponse<PurchaseRequestDraft> response = await chatClient.GetResponseAsync<PurchaseRequestDraft>(messages, cancellationToken: cancellationToken);
            if(!response.TryGetResult(out PurchaseRequestDraft draft) || draft == null)
                throw new InvalidOperationException("AI could not read the request. Describe the request in other words.");
            PurchaseRequest request = CreateRequest(draft);
            store.Update(purchase.RequestId, record => {
                record.Item = request.Item;
                record.Quantity = request.Quantity;
                record.Total = request.Total;
            });
            PurchaseCase result = purchase.Clone();
            result.Request = request;
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, result, cancellationToken);
            return new RequestForm { Purchase = result, Mode = RequestFormMode.New };
        }

        static PurchaseRequest CreateRequest(PurchaseRequestDraft draft) {
            CatalogItem catalogItem = PurchaseCatalog.FindItem(draft.Category);
            if(!DateTime.TryParseExact(draft.NeededBy, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime neededBy) || neededBy < TutorialConstants.Today)
                neededBy = TutorialConstants.Today.AddDays(14);
            return new PurchaseRequest {
                Item = catalogItem != null ? catalogItem.Name : (draft.Item ?? "").Trim(),
                Quantity = Math.Max(draft.Quantity, 1),
                UnitPrice = catalogItem != null ? catalogItem.UnitPrice : Math.Max(draft.UnitPrice, 0),
                CostCenter = PurchaseCatalog.FindCostCenter(draft.CostCenter),
                NeededBy = neededBy,
            };
        }
    }

    sealed class ConfirmRequestExecutor : Executor<RequestFormAnswer, PurchaseCase> {
        readonly PurchaseRequestStore store;

        public ConfirmRequestExecutor(string id, PurchaseRequestStore store)
            : base(id, declareCrossRunShareable: true) {
            this.store = store;
        }

        public override async ValueTask<PurchaseCase> HandleAsync(RequestFormAnswer answer, IWorkflowContext context, CancellationToken cancellationToken = default) {
            PurchaseCase purchase = await PurchaseApprovalWorkflow.ReadPurchaseAsync(context, cancellationToken);
            PurchaseRequest request = answer.Request.Clone();
            purchase.Request = request;
            purchase.ConfirmedBy = PurchaseCatalog.Requester;
            // A revision keeps the chosen supplier: the form changes only the quantity and the cost center.
            if(purchase.Supplier != null) {
                purchase.Supplier = purchase.Supplier.Clone();
                purchase.Supplier.Total = request.Total;
            }
            store.Update(purchase.RequestId, record => {
                record.Item = request.Item;
                record.Quantity = request.Quantity;
                record.Total = request.Total;
                record.Status = PurchaseRequestStatus.InProgress;
            });
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, purchase, cancellationToken);
            return purchase;
        }
    }

    // The employee canceled the request. The executor has no outgoing edges, so the run ends here.
    sealed class CancelRequestExecutor : Executor<RequestFormAnswer> {
        readonly PurchaseRequestStore store;

        public CancelRequestExecutor(PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.CancelRequestId, declareCrossRunShareable: true) {
            this.store = store;
        }

        public override async ValueTask HandleAsync(RequestFormAnswer answer, IWorkflowContext context, CancellationToken cancellationToken = default) {
            PurchaseCase purchase = await PurchaseApprovalWorkflow.ReadPurchaseAsync(context, cancellationToken);
            store.Update(purchase.RequestId, record => record.Status = PurchaseRequestStatus.Cancelled);
        }
    }

    // Business rules are plain code: the result does not depend on the AI model.
    sealed class CheckBudgetExecutor : Executor<PurchaseCase, PurchaseCase> {
        public CheckBudgetExecutor()
            : base(PurchaseApprovalWorkflow.CheckBudgetId, declareCrossRunShareable: true) {
        }

        public override async ValueTask<PurchaseCase> HandleAsync(PurchaseCase purchase, IWorkflowContext context, CancellationToken cancellationToken = default) {
            // In a real application, this is a call to the ERP system.
            await Task.Delay(1300, cancellationToken);
            decimal total = purchase.Request.Total;
            PurchaseCase result = purchase.Clone();
            result.Budget = new BudgetCheck {
                IsInCatalog = PurchaseCatalog.Contains(purchase.Request.Item),
                Total = total,
                Available = PurchaseCatalog.AvailableBudget,
                IsOverBudget = total > PurchaseCatalog.AvailableBudget,
                NeedsApproval = total > PurchaseCatalog.ApprovalLimit,
            };
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, result, cancellationToken);
            return result;
        }
    }

    // The request is over the budget: the workflow loops back and asks the employee to change the numbers.
    sealed class PrepareRevisionExecutor : Executor<PurchaseCase, RequestForm> {
        readonly PurchaseRequestStore store;

        public PrepareRevisionExecutor(PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.PrepareRevisionId, declareCrossRunShareable: true) {
            this.store = store;
        }

        public override ValueTask<RequestForm> HandleAsync(PurchaseCase purchase, IWorkflowContext context, CancellationToken cancellationToken = default) {
            store.Update(purchase.RequestId, record => record.Status = PurchaseRequestStatus.NeedsChanges);
            return new ValueTask<RequestForm>(new RequestForm { Purchase = purchase, Mode = RequestFormMode.OverBudget });
        }
    }

    // In a real application, this is a call to the supplier's API.
    sealed class SupplierQuoteExecutor : Executor<PurchaseCase, SupplierOffer> {
        readonly string supplierId;
        readonly TimeSpan delay;

        public SupplierQuoteExecutor(string supplierId, TimeSpan delay)
            : base(PurchaseApprovalWorkflow.QuoteIdPrefix + supplierId, declareCrossRunShareable: true) {
            this.supplierId = supplierId;
            this.delay = delay;
        }

        public override async ValueTask<SupplierOffer> HandleAsync(PurchaseCase purchase, IWorkflowContext context, CancellationToken cancellationToken = default) {
            await Task.Delay(delay, cancellationToken);
            return PurchaseCatalog.GetQuote(supplierId, purchase.Request, TutorialConstants.Today);
        }
    }

    // A fan-in barrier delivers the quotes one by one. The executor collects them in the workflow state,
    // so a checkpoint keeps them, and passes the request on when all quotes are there.
    [SendsMessage(typeof(PurchaseCase))]
    sealed class CollectQuotesExecutor : Executor<SupplierOffer> {
        const string QuotesKey = "Quotes";

        public CollectQuotesExecutor()
            : base(PurchaseApprovalWorkflow.CollectQuotesId, declareCrossRunShareable: true) {
        }

        public override async ValueTask HandleAsync(SupplierOffer offer, IWorkflowContext context, CancellationToken cancellationToken = default) {
            List<SupplierOffer> collected = await context.ReadStateAsync<List<SupplierOffer>>(QuotesKey, cancellationToken: cancellationToken);
            var offers = collected == null ? new List<SupplierOffer>() : new List<SupplierOffer>(collected);
            offers.RemoveAll(item => item.SupplierId == offer.SupplierId);
            offers.Add(offer);
            if(offers.Count < PurchaseCatalog.SupplierIds.Count) {
                await context.QueueStateUpdateAsync(QuotesKey, offers, cancellationToken: cancellationToken);
                return;
            }
            await context.QueueStateUpdateAsync(QuotesKey, new List<SupplierOffer>(), cancellationToken: cancellationToken);
            PurchaseCase purchase = await PurchaseApprovalWorkflow.ReadPurchaseAsync(context, cancellationToken);
            purchase.Offers = PurchaseCatalog.SupplierIds.Select(id => offers.First(item => item.SupplierId == id)).ToList();
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, purchase, cancellationToken);
            await context.SendMessageAsync(purchase, cancellationToken: cancellationToken);
        }
    }

    // AI recommends an offer. The code checks the answer: the offer must exist and arrive on time.
    sealed class RecommendSupplierExecutor : Executor<PurchaseCase, SupplierChoiceRequest> {
        readonly IChatClient chatClient;

        public RecommendSupplierExecutor(IChatClient chatClient)
            : base(PurchaseApprovalWorkflow.RecommendSupplierId, declareCrossRunShareable: true) {
            this.chatClient = chatClient;
        }

        public override async ValueTask<SupplierChoiceRequest> HandleAsync(PurchaseCase purchase, IWorkflowContext context, CancellationToken cancellationToken = default) {
            List<SupplierOffer> offers = purchase.Offers;
            string list = string.Join("\n", offers.Select(offer =>
                "- id: " + offer.SupplierId + ", total: " + offer.Total.ToString(CultureInfo.InvariantCulture) + " USD, delivery in " +
                offer.DeliveryDays.ToString(CultureInfo.InvariantCulture) + " days, arrives on time: " + (offer.IsLate ? "no" : "yes") + ", rating: " + offer.Rating));
            var messages = new List<ChatMessage> {
                new ChatMessage(ChatRole.System,
                    "You help a purchasing team choose a supplier. " +
                    "Recommend the offer with the lowest total among the offers that arrive on time. " +
                    "When no offer arrives on time, recommend the fastest one."),
                new ChatMessage(ChatRole.User, "Item: " + purchase.Request.Quantity.ToString(CultureInfo.InvariantCulture) + " x " + purchase.Request.Item + "\nOffers:\n" + list),
            };
            ChatResponse<SupplierRecommendationDraft> response = await chatClient.GetResponseAsync<SupplierRecommendationDraft>(messages, cancellationToken: cancellationToken);
            SupplierOffer recommended = null;
            if(response.TryGetResult(out SupplierRecommendationDraft draft) && draft != null)
                recommended = offers.FirstOrDefault(offer => offer.SupplierId == (draft.SupplierId ?? "").Trim() && !offer.IsLate);
            if(recommended == null)
                recommended = PurchaseCatalog.GetBestOffer(offers);
            return new SupplierChoiceRequest { Purchase = purchase, RecommendedSupplierId = recommended.SupplierId };
        }
    }

    sealed class ApplySupplierExecutor : Executor<SupplierChoiceAnswer, PurchaseCase> {
        readonly PurchaseRequestStore store;

        public ApplySupplierExecutor(PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.ApplySupplierId, declareCrossRunShareable: true) {
            this.store = store;
        }

        public override async ValueTask<PurchaseCase> HandleAsync(SupplierChoiceAnswer answer, IWorkflowContext context, CancellationToken cancellationToken = default) {
            PurchaseCase purchase = await PurchaseApprovalWorkflow.ReadPurchaseAsync(context, cancellationToken);
            SupplierOffer offer = purchase.Offers.FirstOrDefault(item => item.SupplierId == answer.SupplierId);
            if(offer == null)
                throw new InvalidOperationException("Unknown supplier '" + answer.SupplierId + "'.");
            purchase.Supplier = offer;
            purchase.Request = purchase.Request.Clone();
            purchase.Request.UnitPrice = offer.UnitPrice;
            store.Update(purchase.RequestId, record => record.Total = offer.Total);
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, purchase, cancellationToken);
            return purchase;
        }
    }

    // In a real application, this step sends the request to the manager by email.
    sealed class SendApprovalExecutor : Executor<PurchaseCase, ManagerApprovalRequest> {
        readonly PurchaseRequestStore store;

        public SendApprovalExecutor(PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.SendApprovalId, declareCrossRunShareable: true) {
            this.store = store;
        }

        public override async ValueTask<ManagerApprovalRequest> HandleAsync(PurchaseCase purchase, IWorkflowContext context, CancellationToken cancellationToken = default) {
            await Task.Delay(900, cancellationToken);
            store.Update(purchase.RequestId, record => {
                record.Status = PurchaseRequestStatus.WaitingForApproval;
                record.ReplyDueUtc = DateTime.UtcNow + PurchaseApprovalWorkflow.ManagerReplyDelay;
                record.Approved = null;
                record.ManagerComment = null;
                record.IsReplyApplied = false;
            });
            return new ManagerApprovalRequest { Purchase = purchase };
        }
    }

    sealed class RecordApprovalExecutor : Executor<ManagerDecision, PurchaseCase> {
        readonly PurchaseRequestStore store;

        public RecordApprovalExecutor(PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.RecordApprovalId, declareCrossRunShareable: true) {
            this.store = store;
        }

        public override async ValueTask<PurchaseCase> HandleAsync(ManagerDecision decision, IWorkflowContext context, CancellationToken cancellationToken = default) {
            PurchaseCase purchase = await PurchaseApprovalWorkflow.ReadPurchaseAsync(context, cancellationToken);
            purchase.ApprovedBy = PurchaseCatalog.Manager;
            purchase.ManagerComment = decision.Comment;
            store.Update(purchase.RequestId, record => {
                record.Status = PurchaseRequestStatus.Approved;
                record.IsReplyApplied = true;
            });
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, purchase, cancellationToken);
            return purchase;
        }
    }

    // The manager rejected the request. AI applies the manager's comment, and the workflow loops back to the employee.
    sealed class ApplyManagerCommentExecutor : Executor<ManagerDecision, RequestForm> {
        readonly IChatClient chatClient;
        readonly PurchaseRequestStore store;

        public ApplyManagerCommentExecutor(IChatClient chatClient, PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.ApplyManagerCommentId, declareCrossRunShareable: true) {
            this.chatClient = chatClient;
            this.store = store;
        }

        public override async ValueTask<RequestForm> HandleAsync(ManagerDecision decision, IWorkflowContext context, CancellationToken cancellationToken = default) {
            PurchaseCase purchase = await PurchaseApprovalWorkflow.ReadPurchaseAsync(context, cancellationToken);
            PurchaseRequest request = purchase.Request;
            var messages = new List<ChatMessage> {
                new ChatMessage(ChatRole.System, "You revise purchase requests after a manager's comment. Keep the item and the unit price, and change only the quantity."),
                new ChatMessage(ChatRole.User,
                    "Request: " + request.Quantity.ToString(CultureInfo.InvariantCulture) + " x " + request.Item + ", " +
                    request.UnitPrice.ToString(CultureInfo.InvariantCulture) + " USD each.\nManager's comment: " + decision.Comment),
            };
            ChatResponse<RevisionDraft> response = await chatClient.GetResponseAsync<RevisionDraft>(messages, cancellationToken: cancellationToken);
            // The code checks the answer: the revised total must be under the approval limit.
            int quantity = response.TryGetResult(out RevisionDraft draft) && draft != null ? draft.Quantity : 0;
            if(quantity < 1 || quantity * request.UnitPrice > PurchaseCatalog.ApprovalLimit)
                quantity = Math.Max(1, (int)Math.Floor(PurchaseCatalog.ApprovalLimit / request.UnitPrice));
            purchase.IsRevisedAfterRejection = true;
            purchase.ManagerComment = decision.Comment;
            store.Update(purchase.RequestId, record => {
                record.Status = PurchaseRequestStatus.NeedsChanges;
                record.IsReplyApplied = true;
            });
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, purchase, cancellationToken);
            PurchaseCase proposal = purchase.Clone();
            proposal.Request = request.Clone();
            proposal.Request.Quantity = quantity;
            return new RequestForm { Purchase = proposal, Mode = RequestFormMode.Rejected, OriginalQuantity = request.Quantity };
        }
    }

    sealed class CreateOrderExecutor : Executor<PurchaseCase, PurchaseCase> {
        readonly PurchaseRequestStore store;

        public CreateOrderExecutor(PurchaseRequestStore store)
            : base(PurchaseApprovalWorkflow.CreateOrderId, declareCrossRunShareable: true) {
            this.store = store;
        }

        public override async ValueTask<PurchaseCase> HandleAsync(PurchaseCase purchase, IWorkflowContext context, CancellationToken cancellationToken = default) {
            // In a real application, this step saves the order in the ERP system and generates a PDF.
            await Task.Delay(1400, cancellationToken);
            PurchaseCase result = purchase.Clone();
            result.Order = new PurchaseOrderInfo {
                Number = PurchaseCatalog.GetOrderNumber(purchase.RequestId, TutorialConstants.Today),
                Supplier = purchase.Supplier.Name,
                Total = purchase.Request.Total,
                DeliveryDays = purchase.Supplier.DeliveryDays,
            };
            store.Update(purchase.RequestId, record => {
                record.Status = PurchaseRequestStatus.Ordered;
                record.Total = result.Order.Total;
            });
            await PurchaseApprovalWorkflow.SavePurchaseAsync(context, result, cancellationToken);
            return result;
        }
    }
}
#End If
