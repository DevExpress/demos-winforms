using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Text;
using DevExpress.XtraEditors;

namespace DevExpress.AI.Demos {
    class CollapsibleDescriptionController {
        const string ToggleLink = "toggleDescription";
        readonly LabelControl label;
        bool isExpanded;
        string description;
        Control moduleContainer;
        Padding basePadding;
        bool isUpdatingLayout;

        public CollapsibleDescriptionController(LabelControl label) {
            this.label = label;
            basePadding = label.Padding;
            label.AutoSizeMode = LabelAutoSizeMode.Vertical;
            label.HyperlinkClick += (s, e) => {
                if(e.Link != ToggleLink)
                    return;
                isExpanded = !isExpanded;
                UpdateText();
            };
            label.PaddingChanged += (s, e) => {
                if(isUpdatingLayout)
                    return;
                basePadding = label.Padding;
                UpdateLayout();
            };
            label.SizeChanged += (s, e) => UpdateLayout();
            UpdateText();
        }
        public void ShowModule(Control moduleContainer, string description) {
            this.moduleContainer = moduleContainer;
            this.description = description;
            UpdateText();
            var form = label.FindForm();
            if(form != null && form.IsHandleCreated)
                form.BeginInvoke(new Action(UpdateLayout));
        }
        void UpdateText() {
            textWidth = GetTextWidth();
            if(string.IsNullOrEmpty(description)) {
                label.Text = description;
                return;
            }
            string text = description.Trim();
            if(isExpanded) {
                label.Text = text + " " + CreateToggleLink("Show less");
                return;
            }
            string firstParagraph = GetFirstParagraph(text);
            if(firstParagraph == text && FitsOneLine(text))
                label.Text = text;
            else
                label.Text = FitToOneLine(firstParagraph, " " + CreateToggleLink("Show more"));
        }
        static string CreateToggleLink(string text) {
            return "<href=" + ToggleLink + ">" + text + "</href>";
        }
        static string GetFirstParagraph(string text) {
            int end = text.IndexOfAny(new[] { '\r', '\n' });
            return end < 0 ? text : text.Substring(0, end);
        }
        #region One-line collapsed text
        int textWidth;
        int GetTextWidth() {
            return label.ClientSize.Width - label.Padding.Horizontal;
        }
        string FitToOneLine(string text, string suffix) {
            if(FitsOneLine(text + suffix))
                return text + suffix;
            var wordEnds = GetWordEnds(text);
            string result = "…" + suffix;
            int low = 0, high = wordEnds.Count - 1;
            while(low <= high) {
                int middle = (low + high) / 2;
                string candidate = CutHtml(text, wordEnds[middle]) + "…" + suffix;
                if(FitsOneLine(candidate)) {
                    result = candidate;
                    low = middle + 1;
                }
                else
                    high = middle - 1;
            }
            return result;
        }
        bool FitsOneLine(string html) {
            if(textWidth <= 0 || !label.IsHandleCreated)
                return true;
            using(var graphics = label.CreateGraphics())
            using(var cache = new GraphicsCache(graphics))
            using(var appearance = (AppearanceObject)label.Appearance.Clone()) {
                appearance.TextOptions.WordWrap = WordWrap.Wrap;
                int lineHeight = StringPainter.Default.Calculate(cache, appearance, "Wg", textWidth).Bounds.Height;
                return StringPainter.Default.Calculate(cache, appearance, html, textWidth).Bounds.Height <= lineHeight;
            }
        }
        static List<int> GetWordEnds(string html) {
            var result = new List<int>();
            bool inTag = false;
            for(int i = 0; i < html.Length; i++) {
                if(html[i] == '<')
                    inTag = true;
                else if(html[i] == '>')
                    inTag = false;
                else if(!inTag && html[i] == ' ' && i > 0 && html[i - 1] != ' ')
                    result.Add(i);
            }
            return result;
        }
        static string CutHtml(string html, int length) {
            string result = html.Substring(0, length).TrimEnd(' ', ',', ';', ':', '.');
            int opened = result.Split(new[] { "<b>" }, StringSplitOptions.None).Length;
            int closed = result.Split(new[] { "</b>" }, StringSplitOptions.None).Length;
            return opened > closed ? result + "</b>" : result;
        }
        #endregion
        void UpdateLayout() {
            if(isUpdatingLayout || label.Parent == null)
                return;
            isUpdatingLayout = true;
            try {
                int left = basePadding.Left, right = basePadding.Right, cardGap = 0;
                var card = FindModuleCard();
                if(card != null) {
                    var cardBounds = label.Parent.RectangleToClient(card.RectangleToScreen(card.DisplayRectangle));
                    // Without the rounded style (any skin but WXI) the display rectangle has no inset, so the base padding stays
                    int cardInset = cardBounds.Left - label.Left;
                    if(cardInset > 0) {
                        left = cardInset;
                        right = cardInset;
                    }
                    cardGap = Math.Max(0, label.Top - cardBounds.Bottom);
                }
                int gap = (cardGap + basePadding.Top + basePadding.Bottom) / 2;
                var padding = new Padding(left, Math.Max(0, gap - cardGap), right, gap);
                if(label.Padding != padding)
                    label.Padding = padding;
                if(!isExpanded && GetTextWidth() != textWidth)
                    UpdateText();
            }
            finally {
                isUpdatingLayout = false;
            }
        }
        RoundedSkinPanel FindModuleCard() {
            if(moduleContainer == null)
                return null;
            var corner = new Point(moduleContainer.DisplayRectangle.Left, moduleContainer.DisplayRectangle.Bottom);
            var pending = new Queue<Control>();
            pending.Enqueue(moduleContainer);
            while(pending.Count > 0) {
                foreach(Control child in pending.Dequeue().Controls) {
                    if(!child.Visible)
                        continue;
                    if(child is RoundedSkinPanel panel) {
                        var bounds = moduleContainer.RectangleToClient(panel.RectangleToScreen(panel.ClientRectangle));
                        if(Math.Abs(bounds.Left - corner.X) <= 1 && Math.Abs(bounds.Bottom - corner.Y) <= 1)
                            return panel;
                    }
                    pending.Enqueue(child);
                }
            }
            return null;
        }
    }
}
