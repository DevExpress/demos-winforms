#If NET
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using DevExpress.AI.Demos.Agents.WorkflowVisualization;
using DevExpress.AIIntegration.Agents.Workflows;
using DevExpress.AIIntegration.Chat;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos {
    // A purchasing assistant in front of the purchase workflow. It answers the employee in the chat
    // and starts the workflow when the employee asks to buy something. A chat holds one purchase request:
    // in a chat with a request, the assistant only answers questions about it.
    public sealed class PurchaseAssistant : IChatResponseProvider {
        // The model calls this function when the employee needs to buy something. The function is only declared:
        // the assistant starts the purchase workflow itself.
        static readonly AIFunctionDeclaration StartPurchaseRequest = AIFunctionFactory.CreateDeclaration(
            "start_purchase_request",
            "Starts a purchase request when the employee needs, wants or asks to buy any goods or services.",
            JsonDocument.Parse("{\"type\":\"object\",\"properties\":{}}").RootElement);

        readonly IChatClient chatClient;
        readonly IChatResponseProvider workflow;
        readonly PurchaseRequestStore store;

        public PurchaseAssistant(IChatClient chatClient, IChatResponseProvider workflow, PurchaseRequestStore store) {
            this.chatClient = chatClient;
            this.workflow = workflow;
            this.store = store;
        }

        public async IAsyncEnumerable<ChatResponseUpdate> GetResponseAsync(IEnumerable<ChatMessage> messages, bool useStreaming = true, string conversationId = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default) {
            List<ChatMessage> list = messages.ToList();
            // While the chat gets a response, the grid does not open another request: that would stop the response.
            store.BeginResponse();
            try {
                // An answer to a card of the workflow goes on with the workflow.
                if(!IsAnswerToWorkflow(list)) {
                    string requestId = FindRequestId(list);
                    bool isPurchaseRequest = false;
                    ChatOptions options = requestId == null ? new ChatOptions { Tools = new List<AITool> { StartPurchaseRequest } } : null;
                    // The answer goes to the chat word by word. A call of the function means a purchase request.
                    await foreach(ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(CreatePrompt(list, requestId), options, cancellationToken)) {
                        if(update.Contents.OfType<FunctionCallContent>().Any()) {
                            isPurchaseRequest = true;
                            break;
                        }
                        // An update without text (the start of a function call) is not passed on: the chat would start
                        // a message for it, and the workflow run would then go to a second message.
                        if(string.IsNullOrEmpty(update.Text))
                            continue;
                        yield return update;
                    }
                    if(!isPurchaseRequest)
                        yield break;
                }
                await foreach(ChatResponseUpdate update in workflow.GetResponseAsync(list, useStreaming, conversationId, cancellationToken))
                    yield return update;
            }
            finally {
                store.EndResponse();
            }
        }

        // The model reads the conversation of the employee and the assistant, and the request of the chat as the chat shows it.
        // The chat's own system message is left out: this prompt has its own.
        List<ChatMessage> CreatePrompt(List<ChatMessage> messages, string requestId) {
            string instructions = "You are a purchasing assistant. Answer in one or two short sentences, in plain text.";
            if(requestId == null)
                instructions += " When the employee needs, wants or asks to buy any goods or services, call start_purchase_request and write nothing:" +
                    " the purchase workflow asks for the details. You cannot compare or recommend products.";
            else
                instructions += " This chat holds purchase request " + requestId + "; another purchase needs a new chat.";
            var prompt = new List<ChatMessage> { new ChatMessage(ChatRole.System, instructions) };
            bool isRunAdded = false;
            foreach(ChatMessage message in messages) {
                if(IsConversation(message))
                    prompt.Add(new ChatMessage(message.Role, message.Text));
                // The run has no text: a short reply tells the model that the messages above became the request.
                else if(requestId != null && !isRunAdded && message.Contents.OfType<WorkflowRunContent>().Any()) {
                    prompt.Add(new ChatMessage(ChatRole.Assistant, "Purchase request " + requestId + " was created from the messages above."));
                    isRunAdded = true;
                }
            }
            // The state goes last, after the conversation, so that the model trusts it over what the conversation says.
            if(requestId != null)
                prompt.Add(new ChatMessage(ChatRole.System, DescribeState(messages, requestId)));
            return prompt;
        }

        // The current state of the request, built from its run and its record for every message.
        string DescribeState(List<ChatMessage> messages, string requestId) {
            WorkflowRun run = messages.SelectMany(message => message.Contents.OfType<WorkflowRunContent>()).Last().Run;
            PurchaseRequestRecord record = store.Find(requestId);
            string state = "Current state of " + requestId + ", true even if the conversation says otherwise." +
                "\nStatus: " + PurchaseApprovalPresentation.GetStatus(run, record, out string statusCss) + ".";
            string nextStep = GetNextStep(run, record);
            if(nextStep != null)
                state += "\nNext step: " + nextStep + ".";
            return state + "\nSteps:" + DescribeSteps(run);
        }

        // The request as the chat shows it: the same steps, states and texts. The model knows the workflow only from them.
        static string DescribeSteps(WorkflowRun run) {
            var text = new StringBuilder();
            foreach(WorkflowDisplayStep step in PurchaseApprovalPresentation.Steps.GetSteps(run)) {
                string state = step.State == WorkflowStepState.Input ? "waits for the employee in its card above" : step.State.ToString();
                text.Append("\n- ").Append(step.Title).Append(" (").Append(state).Append("): ").Append(step.Text);
                foreach(WorkflowStepLine line in step.Lines)
                    text.Append("; ").Append(line.Text);
            }
            return text.ToString();
        }

        // What the employee does next, by the card the run waits at in the chat.
        static string GetNextStep(WorkflowRun run, PurchaseRequestRecord record) {
            switch(WorkflowPresentation.GetPendingPortId(run)) {
                case PurchaseApprovalWorkflow.CheckDetailsPortId:
                    return "the form above is shown; the employee checks the details and presses Confirm";
                case PurchaseApprovalWorkflow.ReviseRequestPortId:
                    return "the form above is shown; the employee changes the numbers and presses Confirm";
                case PurchaseApprovalWorkflow.ChooseSupplierPortId:
                    return "the supplier card above is shown; the employee chooses a supplier and presses Use this supplier";
                case PurchaseApprovalWorkflow.ManagerApprovalPortId:
                    return record != null && record.HasManagerReply
                        ? "the manager replied; the employee presses Continue the workflow in the manager's card above"
                        : "the manager has not replied yet; meanwhile, the employee can start another request in a new chat";
                default:
                    return null;
            }
        }

        // A text of the employee or the assistant.
        public static bool IsConversation(ChatMessage message) =>
            (message.Role == ChatRole.User || message.Role == ChatRole.Assistant) && !string.IsNullOrWhiteSpace(message.Text);

        static bool IsAnswerToWorkflow(List<ChatMessage> messages) =>
            messages.Count > 0 && messages[messages.Count - 1].Contents.OfType<InputResponseContent>().Any();

        // The request of this chat: the latest run snapshot carries its number.
        // A failed run does not count, so the employee can try again in the same chat.
        static string FindRequestId(List<ChatMessage> messages) {
            WorkflowRun run = messages.SelectMany(message => message.Contents.OfType<WorkflowRunContent>()).LastOrDefault()?.Run;
            return run == null || run.Status == WorkflowStatus.Failed ? null : PurchaseApprovalWorkflow.GetRequestId(run);
        }
    }
}
#End If
