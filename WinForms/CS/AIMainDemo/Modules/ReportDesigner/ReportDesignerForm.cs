using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Drawing;
using System.Linq;
using DevExpress.AI.Demos.Properties;
using DevExpress.AIIntegration.WinForms.Reporting.Internal;
using DevExpress.DXperience.Demos;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Extensions;
using DevExpress.Utils.Frames;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraReports.Design;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.UserDesigner;

namespace DevExpress.AI.Demos {
    public partial class ReportDesignerForm : RibbonForm {
        readonly GuideInfo[] guides;
        readonly GuideController guideController;

        public ReportDesignerForm() {
            InitializeComponent();
            guides = GetGuides();
            guideController = new GuideController(this, guides);
            LookAndFeel.StyleChanged += OnLookAndFeelStyleChanged;

#if NET
            behaviorManager1.Attach<DevExpress.AIIntegration.WinForms.Reporting.ReportModifyBehavior>(reportDesigner1);
#endif
        }
        public XRDesignPanel ActiveXRDesignPanel { get { return reportDesigner1.ActiveDesignPanel; } }

        public void OpenReport(XtraReport report) {
            reportDesigner1.OpenReport(report);
        }

        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            UpdateGuideImages();
            guideController.ShowGuides();
        }

        void OnLookAndFeelStyleChanged(object sender, EventArgs e) {
            UpdateGuideImages();
            guideController.RefreshCurrentGuide();
        }

        void UpdateGuideImages() {
            bool isDark = IsDarkTheme(LookAndFeel);
            foreach(var guide in guides.OfType<ThemedGuideInfo>())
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

        object FindTestDataItem() {
            return ribbonControl1.PageHeaderItemLinks.FirstOrDefault(a => a.Item is TestDataSourceBarButtonItem);
        }

        GuideInfo[] GetGuides() {
            List<GuideInfo> guides = new List<GuideInfo> {
                new ThemedGuideInfo() {
                    LightImage = Resources.ai_reports_localizationGuide,
                    DarkImage = Resources.ai_reports_localizationGuideDark,
                    Title = "Localization",
                    Description = "Use AI-powered localization to translate report content to a different language with a single click.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTarget = FindSmartTagControl
                },
                new ThemedGuideInfo() {
                    LightImage = Resources.ai_reports_wizardGuide,
                    DarkImage = Resources.ai_reports_wizardGuideDark,
                    Title = "Report Creation",
                    Description = "Run the Report Wizard to generate a new report layout based on a natural language prompt.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTarget = () => commandBarItem6
                },
                new ThemedGuideInfo() {
                    LightImage = Resources.ai_reports_expressionGuide,
                    DarkImage = Resources.ai_reports_expressionGuideDark,
                    Title = "Prompt-to-Expression",
                    Description = "Generate a data binding expression or a filter condition based on a natural language prompt.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTarget = FindSmartTagControl
                },
                new ThemedGuideInfo() {
                    LightImage = Resources.ai_reports_test_dataGuide,
                    DarkImage = Resources.ai_reports_test_dataGuideDark,
                    Title = "Test Data Preview",
                    Description = "Preview your report with AI-generated test data before connecting to a live source.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTarget = FindTestDataItem
                },
                new ThemedGuideInfo() {
                    LightImage = Resources.ai_reports_troubleshooterGuide,
                    DarkImage = Resources.ai_reports_troubleshooterGuideDark,
                    Title = "Troubleshooter",
                    Description = "An AI assistant can detect report layout issues. Review and apply suggested fixes.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTargetScreenBounds = FindAISmartTagBounds
                },
                new ThemedGuideInfo() {
                    LightImage = Resources.ai_reports_optimizerGuide,
                    DarkImage = Resources.ai_reports_optimizerGuideDark,
                    Title = "Optimizer",
                    Description = "An AI assistant can improve report structure and formatting.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTargetScreenBounds = FindAISmartTagBounds
                }
            };
#if NET
            guides.Add(new ThemedGuideInfo() {
                LightImage = Resources.ai_reports_chatGuide,
                DarkImage = Resources.ai_reports_chatGuideDark,
                Title = "Report Modification",
                Description = "Chat with an AI Assistant to make adjustments to your report layout.",
                Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Left,
                GetTarget = FindAIAssistantPanel
            });
#endif
            return guides.ToArray();
        }

        Rectangle FindAISmartTagBounds() {
            var panel = reportDesigner1.ActiveDesignPanel;
            var host = panel.GetService<IDesignerHost>();
            var selection = (ISelectionService)host.GetService(typeof(ISelectionService));
            if(selection.PrimarySelection != panel.Report)
                selection.SetSelectedComponents(new[] { panel.Report });
            var selectionUI = (FrameSelectionUIService)host.GetService(typeof(FrameSelectionUIService));
            var smartTag = selectionUI.SelectionItems
                .OfType<SmartTagSelectionItem>().FirstOrDefault(x => x.Control == panel.Report);
            return smartTag?.GetItemScreenBounds("AISmartTagButton") ?? Rectangle.Empty;
        }

        object FindSmartTagControl() {
            var designer = reportDesigner1.ActiveDesignPanel.GetService<IDesignerHost>()
                .GetDesigner(reportDesigner1.ActiveDesignPanel.Report) as ReportDesignerBase;
            return designer.ReportFrame.CollectControls(x => x.GetType().Name.Contains("CornerPanel")).FirstOrDefault();
        }
#if NET
        object FindAIAssistantPanel() {
            var aiAssistant = xrDesignDockManager1.Panels.Union(xrDesignDockManager1.RootPanels).FirstOrDefault(x => x.Text == "AI Assistant");
            xrDesignDockManager1.ActivePanel = aiAssistant;
            return aiAssistant;
        }
#endif

        sealed class ThemedGuideInfo : GuideInfo {
            public Image LightImage { get; set; }
            public Image DarkImage { get; set; }

            public void UpdateImage(bool isDark) {
                Image = isDark ? DarkImage : LightImage;
            }
        }
    }
}
