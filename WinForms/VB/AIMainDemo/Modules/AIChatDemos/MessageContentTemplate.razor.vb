#If NET
using Microsoft.AspNetCore.Components;
using DevExpress.AIIntegration.Blazor.Chat;

namespace DevExpress.AI.Demos {
    public partial class MessageContentTemplate : ComponentBase {
        [Parameter] public BlazorChatMessage Context { get; set; } = default!;
        [Parameter] public bool RenderMarkdown { get; set; }
    }
}
#End If
