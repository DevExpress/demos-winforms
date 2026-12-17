using System;
using System.IO;
using Markdig;
using Markdig.Renderers;

namespace DevExpress.AI.Demos {
    public static class MarkdownRenderHelper {
        static readonly MarkdownPipeline MarkdownPipeline = new MarkdownPipelineBuilder()
            .DisableHtml()
            .UseGridTables()
            .UsePipeTables()
            .Build();

        public static string ToHtml(string markdown) {
            using var writer = new StringWriter();
            var renderer = new HtmlRenderer(writer) { LinkRewriter = RewriteLink };
            Markdown.Convert(markdown, renderer, MarkdownPipeline);
            return writer.ToString().Trim();
        }

        static string RewriteLink(string link) {
            if(!Uri.TryCreate(link, UriKind.Absolute, out var uri))
                return string.Empty;
            if(uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                return link;
            return string.Empty;
        }
    }
}
