using DevExpress.Utils;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System;
using System.ComponentModel.Design;
using DevExpress.XtraBars.Ribbon;
using DevExpress.AIIntegration.WinForms.Reporting;
using DevExpress.DXperience.Demos;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Extensions;
using DevExpress.Utils.Frames;
using DevExpress.Utils.VisualEffects;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.Design;

namespace DevExpress.AI.ReportDesigner.Demo {
    public partial class ReportDesignerForm : RibbonForm {
        const string TroubleshooterTitle = "Report Troubleshooting";
        const string OptimizerTitle = "Report Optimization";
        const string TroubleshooterGuideDescription = "An AI assistant can detect report layout issues. Review and apply suggested fixes.";
        const string OptimizerGuideDescription = "An AI assistant can improve report structure and formatting.";
        const string LearnMoreLink = "<href=https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting>Learn More</href>";
        readonly ThemedGuideInfo[] guides;
        readonly GuideController guideController;

        public ReportDesignerForm() {
            InitializeComponent();
#if NET
            behaviorManager1.Attach<ReportModifyBehavior>(reportDesigner1);
#endif
            Icon = LoadDefaultIcon();
            guides = new[] {
                CreateGuide("Troubleshooter", TroubleshooterGuideDescription, "AITroubleshooterGuide"),
                CreateGuide("Optimizer", OptimizerGuideDescription, "AIOptimizerGuide")
            };
            guideController = new GuideController(this, guides);
            LookAndFeel.StyleChanged += OnLookAndFeelStyleChanged;
            Disposed += (s, e) => {
                guideController.Dispose();
                foreach(var guide in guides)
                    guide.DisposeImages();
            };
        }

        internal static bool ShowStartScreen() {
            using(var form = new XtraForm { Text = "AI-powered Report Designer", StartPosition = FormStartPosition.CenterScreen }) {
                var gallery = new FeatureGalleryControl { Dock = DockStyle.Top };
                var scrollPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(12) };
                var runButton = new SimpleButton { Text = "Run Report Designer", AutoSize = true, DialogResult = DialogResult.OK };
                form.SuspendLayout();
                form.AutoScaleDimensions = new SizeF(96F, 96F);
                form.AutoScaleMode = AutoScaleMode.Dpi;
                scrollPanel.Controls.Add(gallery);
                buttonPanel.Controls.Add(runButton);
                form.Controls.Add(scrollPanel);
                form.Controls.Add(buttonPanel);
                form.AcceptButton = runButton;
                form.ClientSize = new Size(640, 320);
                form.ResumeLayout(false);
                form.Shown += (s, e) => {
                    var skin = CommonSkins.GetSkin(form.LookAndFeel);
                    scrollPanel.BackColor = skin.TranslateColor(SystemColors.Window);
                    gallery.UpdateThemeColors(scrollPanel.BackColor, skin.TranslateColor(SystemColors.WindowText));
                    gallery.InitializeGallery(new[] {
                        new FeatureTileInfo {
                            Caption = TroubleshooterTitle,
                            Description = "Use an AI Assistant to troubleshoot report design-related issues: apply fixes automatically or review suggestions manually.\r\n" + LearnMoreLink
                        },
                        new FeatureTileInfo {
                            Caption = OptimizerTitle,
                            Description = "Use an AI Assistant to optimize report design and generate cleaner, more consistent layouts (with fewer redundant elements and styles).\r\n" + LearnMoreLink
                        }
                    });
                };
                return form.ShowDialog() == DialogResult.OK;
            }
        }

        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            reportDesigner1.OpenReport(new XtraReportsDemos.NorthwindTraders.InvoiceReport());
        }

        protected override void OnShown(EventArgs e) {
            base.OnShown(e);
            UpdateGuideImages();
            guideController.ShowGuides();
        }

        void OnLookAndFeelStyleChanged(object sender, EventArgs e) {
            UpdateGuideImages();
            guideController.RefreshCurrentGuide();
        }

        void UpdateGuideImages() {
            bool isDark = IsDarkTheme(LookAndFeel);
            foreach(var guide in guides)
                guide.UpdateImage(isDark);
        }

        static bool IsDarkTheme(UserLookAndFeel lookAndFeel) {
            if(lookAndFeel.ActiveStyle != ActiveLookAndFeelStyle.Skin)
                return false;
            var defaultPalette = CommonSkins.GetSkin(lookAndFeel).SvgPalettes[Skin.DefaultSkinPaletteName];
            var palette = defaultPalette?.CustomPalette ?? defaultPalette;
            if(palette == null)
                return FrameHelper.IsDarkSkin(lookAndFeel);
            var paletteColor = palette["Paint High"] ?? palette["Edit Background 0"];
            if(paletteColor == null)
                return FrameHelper.IsDarkSkin(lookAndFeel);
            return paletteColor.Value.R < 120 && paletteColor.Value.G < 120 && paletteColor.Value.B < 120;
        }

        ThemedGuideInfo CreateGuide(string title, string description, string imageName) {
            return new ThemedGuideInfo {
                Title = title,
                Description = description,
                LightImage = GetResourceImage(imageName),
                DarkImage = GetResourceImage(imageName + "Dark"),
                Location = GuideFlyoutLocation.Right,
                GetTargetScreenBounds = FindAISmartTagBounds
            };
        }

        static Image GetResourceImage(string name) {
            return ResourceImageHelper.CreateImageFromResources("DevExpress.AI.ReportDesigner.Demo.Resources." + name + ".png", typeof(ReportDesignerForm).Assembly);
        }

        Rectangle FindAISmartTagBounds() {
            var panel = reportDesigner1.ActiveDesignPanel;
            if(panel == null || panel.IsDisposed)
                return Rectangle.Empty;
            var host = panel.GetService<IDesignerHost>();
            var selection = (ISelectionService)host.GetService(typeof(ISelectionService));
            if(selection.PrimarySelection != panel.Report)
                selection.SetSelectedComponents(new[] { panel.Report });
            var selectionUI = (FrameSelectionUIService)host.GetService(typeof(FrameSelectionUIService));
            var smartTag = selectionUI.SelectionItems.OfType<SmartTagSelectionItem>().FirstOrDefault(x => x.Control == panel.Report);
            return smartTag?.GetItemScreenBounds("AISmartTagButton") ?? Rectangle.Empty;
        }

        Icon LoadDefaultIcon() {
            var assembly = typeof(ReportDesignerForm).Assembly;
            return ResourceImageHelper.CreateIconFromResources(assembly.GetManifestResourceNames().First(x => x.Contains("AppIcon.ico")), assembly);
        }

        sealed class ThemedGuideInfo : GuideInfo {
            public Image LightImage { get; set; }
            public Image DarkImage { get; set; }

            public void UpdateImage(bool isDark) {
                Image = isDark ? DarkImage : LightImage;
            }

            public void DisposeImages() {
                LightImage?.Dispose();
                DarkImage?.Dispose();
            }
        }
    }
}
