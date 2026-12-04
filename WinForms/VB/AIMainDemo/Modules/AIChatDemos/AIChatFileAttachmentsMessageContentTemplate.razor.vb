#If NET
using Microsoft.AspNetCore.Components;
using DevExpress.AIIntegration.Blazor.Chat;
using System;
using System.Collections.Generic;

namespace DevExpress.AI.Demos {
    public enum FileTypes {
        Images,
        Documents,
        Tables
    }

    public partial class AIChatFileAttachmentsMessageContentTemplate : ComponentBase {
        [Parameter] public BlazorChatMessage Context { get; set; } = default!;
        [Parameter] public List<string> ImageExtensions  { get; set; } = default!;
        [Parameter] public string FileIconBase64 { get; set; } = default!;

        string GetImageSrc(AIChatUploadFileInfo file) {
            var base64 = Convert.ToBase64String(file.Data.ToArray());
            return $"data:{file.Type};base64,{base64}";
        }

        string GetFileIconStyle() {
            if(string.IsNullOrEmpty(FileIconBase64))
                return null;
            return $"-webkit-mask-image: url('{FileIconBase64}'); mask-image: url('{FileIconBase64}');";
        }
    }
}
#End If
