using System;
using System.Collections.Generic;
using System.Drawing;
using DevExpress.AI.Demos.Properties;
using DevExpress.DXperience.Demos;
using DevExpress.Skins;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraWaitForm;

namespace DevExpress.AI.Demos {
    public partial class ReportDesignerAIModule : AITutorialControl {
        bool isUpdatingGalleryHeight;

        public ReportDesignerAIModule() {
            InitializeComponent();
            contentPanel.SizeChanged += ContentPanel_SizeChanged;
            gallery.SizeChanged += Gallery_SizeChanged;
        }

        protected override void OnFirstLoad() {
            base.OnFirstLoad();
            btnRunDesigner.Padding = new System.Windows.Forms.Padding(Scale(24), Scale(6), Scale(24), Scale(6));
            UpdateThemeColors();
            gallery.InitializeGallery(GetFeatureInfos());
            UpdateGalleryHeight();
        }

        int Scale(int value) {
            return (int)Math.Round(value * DeviceDpi / 96d);
        }

        IEnumerable<FeatureTileInfo> GetFeatureInfos() {
            return new[] {
                CreateFeatureInfo("Localization", "Use AI-powered localization to translate report content to a different language with a single click.", "https://docs.devexpress.com/XtraReports/405435"),
                CreateFeatureInfo("Report Creation", "Run the Report Wizard to generate a new report layout based on a natural language prompt.", "https://docs.devexpress.com/XtraReports/405460"),
                CreateFeatureInfo("Report Modification", "Chat with an AI Assistant to make adjustments to your report layout (available for .NET 8+).", "https://docs.devexpress.com/XtraReports/405498"),
                CreateFeatureInfo("Test Data Preview", "Preview your report with AI-generated test data before connecting to a live source.", "https://docs.devexpress.com/XtraReports/405566"),
                CreateFeatureInfo("Prompt-to-Expression", "Generate a data binding expression or a filter condition based on a natural language prompt.", "https://docs.devexpress.com/XtraReports/405646"),
                CreateFeatureInfo("Report Troubleshooting", "Use an AI Assistant to troubleshoot report design-related issues: apply fixes automatically or review suggestions manually.","https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting"),
                CreateFeatureInfo("Report Optimization", "Use an AI Assistant to optimize report design and generate cleaner, more consistent layouts (with fewer redundant elements and styles).","https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting"),
            };
        }

        static FeatureTileInfo CreateFeatureInfo(string caption, string description, string link) {
            return new FeatureTileInfo {
                Caption = caption,
                Description = string.Format("{0}\r\n<href={1}>Learn More</href>", description, link)
            };
        }

        void runDesignerBtn_Click(object sender, EventArgs e) {
            var size = new Size();
            using(var form = new DemoWaitForm()) {
                size = form.Size;
            }
            Point waitFormLocation = contentPanel.PointToScreen(new Point((this.Width - size.Width) / 2, (this.Height - size.Height) / 2));
            SplashScreenManager.ShowForm(this, typeof(DemoWaitForm), true, false, SplashFormStartPosition.Manual, waitFormLocation);
            using(XtraReport report = CreateReport())
            using(ReportDesignerForm form = new ReportDesignerForm()) {
                form.WindowState = System.Windows.Forms.FormWindowState.Maximized;
                form.OpenReport(report);
                form.Load += (s, args) => SplashScreenManager.CloseForm(false);
                form.ShowDialog();
            }
        }

        protected virtual XtraReport CreateReport() {
            return new XtraReportsDemos.NorthwindTraders.InvoiceReport();
        }

        protected override void OnLookAndFeelChanged() {
            base.OnLookAndFeelChanged();
            UpdateThemeColors();
        }

        void UpdateThemeColors() {
            var skin = CommonSkins.GetSkin(LookAndFeel);
            var windowColor = skin.TranslateColor(SystemColors.Window);
            var windowTextColor = skin.TranslateColor(SystemColors.WindowText);
            contentPanel.BackColor = windowColor;
            galleryContainerPanel.BackColor = windowColor;
            gallery.UpdateThemeColors(windowColor, windowTextColor);
            lblTitle.Appearance.ForeColor = windowTextColor;
            lblTitle.Appearance.Options.UseForeColor = true;
        }

        void ContentPanel_SizeChanged(object sender, EventArgs e) {
            UpdateGalleryHeight();
        }

        void Gallery_SizeChanged(object sender, EventArgs e) {
            UpdateGalleryHeight();
        }

        void UpdateGalleryHeight() {
            if(isUpdatingGalleryHeight || contentPanel.ClientSize.Width == 0)
                return;

            int availableHeight = contentPanel.ClientSize.Height - contentPanel.Padding.Vertical - lblTitle.Height - buttonPanel.Height;
            int galleryHeight = Math.Min(gallery.Height, Math.Max(0, availableHeight));
            if(galleryContainerPanel.Height == galleryHeight)
                return;

            isUpdatingGalleryHeight = true;
            try {
                galleryContainerPanel.Height = galleryHeight;
            } finally {
                isUpdatingGalleryHeight = false;
            }
        }

    }
}
