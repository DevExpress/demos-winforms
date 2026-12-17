#If NET
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Chat;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos {
    public enum AIChatContentVisualizationKind {
        Reasoning,
        FunctionCalls,
        ToolApproval
    }

    public partial class AIChatContentVisualizationsTemplate : ComponentBase {
        [Parameter] public AIChatContentVisualizationKind Kind { get; set; }
        [Parameter] public BlazorChatMessage Message { get; set; }
        [Parameter] public Func<AIChatToolApprovalRequest, Task> ApproveAsync { get; set; }
        [Parameter] public Func<AIChatToolApprovalRequest, Task> RejectAsync { get; set; }

        record ReasoningStep(string Title, string Text);

        static List<ReasoningStep> ParseReasoningSteps(string reasoningText) {
            var steps = new List<ReasoningStep>();
            string title = null;
            var text = new List<string>();
            void Flush() {
                if(title != null || text.Count > 0)
                    steps.Add(new ReasoningStep(title, string.Join("\n\n", text)));
                title = null;
                text.Clear();
            }
            var paragraphs = reasoningText.Replace("\r\n", "\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach(var paragraph in paragraphs) {
                if(paragraph.Length > 4 && paragraph.StartsWith("**") && paragraph.EndsWith("**") && !paragraph.Contains('\n')) {
                    Flush();
                    title = paragraph.Trim('*');
                }
                else
                    text.Add(paragraph);
            }
            Flush();
            return steps;
        }

        static string GetCallStateText(AIChatFunctionCall call) =>
            call.IsRejected ? "Rejected" : call.Result?.Exception != null ? "Failed" : call.Result != null ? "Completed" : "Running";

        static string GetCallBadgeClass(AIChatFunctionCall call) =>
            call.IsRejected || call.Result?.Exception != null ? "cv-badge is-danger" : call.Result != null ? "cv-badge is-success" : "cv-badge";

        static string GetCallResultText(AIChatFunctionCall call) =>
            call.IsRejected ? "Rejected by the user." : call.Result?.Exception?.Message ?? call.Result?.Result?.ToString();

        static string Arg(FunctionCallContent fc, string key) =>
            fc?.Arguments?.TryGetValue(key, out var v) == true ? v?.ToString() ?? "" : "";

        static string FormatCount(string value) =>
            int.TryParse(value, out var count) ? count.ToString("N0") : value;

        static string GetToolCallTitle(FunctionCallContent fc) =>
            fc?.Name switch {
                "UpdateAccountTier" => $"Bulk update {Arg(fc, "accountCount")} accounts",
                "SendBulkEmail"     => $"Send payment reminders to {Arg(fc, "clientCount")} clients",
                "ArchiveOrders"     => $"Archive {FormatCount(Arg(fc, "recordCount"))} orders",
                _                   => fc?.Name ?? "Tool Call"
            };

        static IEnumerable<(string Key, string Value)> GetToolCallRows(FunctionCallContent fc) {
            switch(fc?.Name) {
                case "UpdateAccountTier":
                    bool isActive = bool.TryParse(Arg(fc, "isActive"), out var a) && a;
                    yield return ("State:", Arg(fc, "state"));
                    yield return ("Filter:", isActive ? "Active accounts" : "Inactive accounts");
                    yield return ("Service level:", Arg(fc, "newTier"));
                    break;
                case "SendBulkEmail":
                    yield return ("Recipients:", Arg(fc, "recipientFilter"));
                    yield return ("Subject:", Arg(fc, "subject"));
                    yield return ("Template:", Arg(fc, "template"));
                    yield return ("Total balance:", Arg(fc, "totalBalance"));
                    break;
                case "ArchiveOrders":
                    // "year" is an exclusive cutoff: orders placed before this year are archived
                    string dateRange = int.TryParse(Arg(fc, "year"), out var cutoff)
                        ? $"{Arg(fc, "startYear")}–{cutoff - 1}"
                        : $"Before {Arg(fc, "year")}";
                    yield return ("Date range:", dateRange);
                    yield return ("Destination:", Arg(fc, "destination"));
                    break;
                default:
                    if(fc?.Arguments is not null) {
                        foreach(var arg in fc.Arguments)
                            yield return (arg.Key, arg.Value?.ToString() ?? "");
                    }
                    break;
            }
        }
    }
}
#End If
