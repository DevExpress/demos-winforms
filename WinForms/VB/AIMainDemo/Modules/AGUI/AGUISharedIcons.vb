#If NET
using Microsoft.AspNetCore.Components;

namespace DevExpress.AI.Demos {
    static class AGUISharedIcons {
        const string SvgStart = "<svg viewBox=\"0 0 24 24\" width=\"20\" height=\"20\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.5\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\">";
        const string SvgEnd = "</svg>";

        public static MarkupString Delete => Svg("<path d=\"M4 7h16M10 11v6M14 11v6M5 7l1 12a2 2 0 0 0 2 2h8a2 2 0 0 0 2-2l1-12M9 7V4h6v3\"/>");
        public static MarkupString Checkmark => Svg("<path d=\"M5 12.5l4.5 4.5L19 7\"/>");
        public static MarkupString Cancel => Svg("<path d=\"M6 6l12 12M18 6L6 18\"/>");
        public static MarkupString CheckmarkCircle => Svg("<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M8 12.5l2.8 2.8L16.5 9.5\"/>");
        public static MarkupString CloseCircle => Svg("<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M9 9l6 6M15 9l-6 6\"/>");

        static MarkupString Svg(string body) => new MarkupString(SvgStart + body + SvgEnd);
    }
}
#End If
