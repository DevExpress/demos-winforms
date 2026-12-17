using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Drawing;
using System.Linq;
using DevExpress.AIIntegration.WinForms.Reporting;
using DevExpress.AIIntegration.WinForms.Reporting.Internal;
using DevExpress.DXperience.Demos;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Extensions;
using DevExpress.Utils.Frames;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraReports.Design;
using RibbonReportDesigner;

namespace XtraReportsDemos {
    public class AIReportDesignerForm : OfficeInspiredMainForm {
        #region fields
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private System.ComponentModel.IContainer components;
        readonly GuideInfo[] guides;
        readonly GuideController guideController;
        #endregion

        #region WinForms designer auto-generated code
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt11 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AIReportDesignerForm));
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt12 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt13 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt14 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt15 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt16 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt17 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt18 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt19 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            DevExpress.AIIntegration.Reporting.AIReportPrompt aiReportPrompt20 = new DevExpress.AIIntegration.Reporting.AIReportPrompt();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.reportDesigner1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            //
            // reportDesigner1
            //
            aiReportPrompt11.Text = resources.GetString("aiReportPrompt11.Text");
            aiReportPrompt11.Title = "Invoice Report";
            aiReportPrompt12.Text = resources.GetString("aiReportPrompt12.Text");
            aiReportPrompt12.Title = "Purchase Order Report";
            aiReportPrompt13.Text = resources.GetString("aiReportPrompt13.Text");
            aiReportPrompt13.Title = "Sales Order Report";
            aiReportPrompt14.Text = resources.GetString("aiReportPrompt14.Text");
            aiReportPrompt14.Title = "Payslip Report";
            aiReportPrompt15.Text = resources.GetString("aiReportPrompt15.Text");
            aiReportPrompt15.Title = "Packing Slip Report";
            aiReportPrompt16.Text = resources.GetString("aiReportPrompt16.Text");
            aiReportPrompt16.Title = "Customer Quote Report";
            aiReportPrompt17.Text = resources.GetString("aiReportPrompt17.Text");
            aiReportPrompt17.Title = "Account Statement Report";
            aiReportPrompt18.Text = resources.GetString("aiReportPrompt18.Text");
            aiReportPrompt18.Title = "Inventory Report";
            aiReportPrompt19.Text = resources.GetString("aiReportPrompt19.Text");
            aiReportPrompt19.Title = "Sales Performance";
            aiReportPrompt20.Text = resources.GetString("aiReportPrompt20.Text");
            aiReportPrompt20.Title = "Employee Directory Report";
            this.behaviorManager1.SetBehaviors(this.reportDesigner1, new DevExpress.Utils.Behaviors.Behavior[] {
            ((DevExpress.Utils.Behaviors.Behavior)(DevExpress.AIIntegration.WinForms.Reporting.ReportPromptToReportBehavior.Create(typeof(DevExpress.AIIntegration.WinForms.Reporting.XRDesignMdiControllerGenerationBehaviorSource), 3, true, null, new DevExpress.AIIntegration.Reporting.AIReportPrompt[] {
                        aiReportPrompt11,
                        aiReportPrompt12,
                        aiReportPrompt13,
                        aiReportPrompt14,
                        aiReportPrompt15,
                        aiReportPrompt16,
                        aiReportPrompt17,
                        aiReportPrompt18,
                        aiReportPrompt19,
                        aiReportPrompt20}))),
            ((DevExpress.Utils.Behaviors.Behavior)(((DevExpress.AIIntegration.WinForms.Reporting.ReportLocalizationBehavior)(DevExpress.Utils.Behaviors.Behavior.Create(typeof(DevExpress.AIIntegration.WinForms.Reporting.ReportLocalizationBehavior), typeof(DevExpress.AIIntegration.WinForms.Reporting.XRDesignMdiControllerLocalizationBehaviorSource), new object[] {
                        ((object)(3)),
                        ((object)(false)),
                        null}))))),
            ((DevExpress.Utils.Behaviors.Behavior)(DevExpress.AIIntegration.WinForms.Reporting.ReportTestDataSourceBehavior.Create(typeof(DevExpress.AIIntegration.WinForms.Reporting.XRDesignMdiControllerTestDataSourceBehaviorSource), 10, null))),
            ((DevExpress.Utils.Behaviors.Behavior)(DevExpress.AIIntegration.WinForms.Reporting.ReportDesignTroubleshooterBehavior.Create(typeof(DevExpress.AIIntegration.WinForms.Reporting.XRDesignMdiControllerTroubleshooterBehaviorSource)))),
            ((DevExpress.Utils.Behaviors.Behavior)(DevExpress.AIIntegration.WinForms.Reporting.ReportDesignOptimizerBehavior.Create(typeof(DevExpress.AIIntegration.WinForms.Reporting.XRDesignMdiControllerOptimizerBehaviorSource)))),
            ((DevExpress.Utils.Behaviors.Behavior)(DevExpress.AIIntegration.WinForms.Reporting.ReportPromptToExpressionBehavior.Create(typeof(DevExpress.AIIntegration.WinForms.Reporting.XRDesignMdiControllerPromptToReportExpressionBehaviorSource))))});
            //
            // AIReportDesignerForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1220, 602);
            this.IconOptions.Icon = ((System.Drawing.Icon)(resources.GetObject("AIReportDesignerForm.IconOptions.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AIReportDesignerForm";
            ((System.ComponentModel.ISupportInitialize)(this.reportDesigner1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        public AIReportDesignerForm() {
            InitializeComponent();
            guides = GetGuides();
            guideController = new GuideController(this, guides);
            LookAndFeel.StyleChanged += OnLookAndFeelStyleChanged;

#if NET
            behaviorManager1.Attach<ReportModifyBehavior>(reportDesigner1);
#endif
        }

        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            ShowGuides();
        }

        void ShowGuides() {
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
            return Ribbon.PageHeaderItemLinks.FirstOrDefault(a => a.Item is TestDataSourceBarButtonItem);
        }

        GuideInfo[] GetGuides() {
            List<GuideInfo> guides = new List<GuideInfo> {
                new ThemedGuideInfo() {
                    LightImage = GetImage("LocalizationGuide"),
                    DarkImage = GetImage("LocalizationGuideDark"),
                    Title = "Localization",
                    Description = "Use AI-powered localization to translate report content to a different language with a single click.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTarget = FindSmartTagControl
                },
                new ThemedGuideInfo() {
                    LightImage = GetImage("WizardGuide"),
                    DarkImage = GetImage("WizardGuideDark"),
                    Title = "Report Creation",
                    Description = "Run the Report Wizard to generate a new report layout based on a natural language prompt.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTarget = () => commandBarItem6
                },
                new ThemedGuideInfo() {
                    LightImage = GetImage("AIExpressionGuide"),
                    DarkImage = GetImage("AIExpressionGuideDark"),
                    Title = "Prompt-to-Expression",
                    Description = "Generate a data binding expression or a filter condition based on a natural language prompt.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTarget = FindSmartTagControl
                },
                new ThemedGuideInfo() {
                    LightImage = GetImage("TestDataGuide"),
                    DarkImage = GetImage("TestDataGuideDark"),
                    Title = "Test Data Preview",
                    Description = "Preview your report with AI-generated test data before connecting to a live source.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTarget = FindTestDataItem
                },
                new ThemedGuideInfo() {
                    LightImage = GetImage("AITroubleshooterGuide"),
                    DarkImage = GetImage("AITroubleshooterGuideDark"),
                    Title = "Troubleshooter",
                    Description = "An AI assistant can detect report layout issues. Review and apply suggested fixes.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTargetScreenBounds = FindAISmartTagBounds
                },
                new ThemedGuideInfo() {
                    LightImage = GetImage("AIOptimizerGuide"),
                    DarkImage = GetImage("AIOptimizerGuideDark"),
                    Title = "Optimizer",
                    Description = "An AI assistant can improve report structure and formatting.",
                    Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right,
                    GetTargetScreenBounds = FindAISmartTagBounds
                }
            };
#if NET
            guides.Add(new ThemedGuideInfo() {
                LightImage = GetImage("ChatGuide"),
                DarkImage = GetImage("ChatGuideDark"),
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
            if(panel == null || panel.IsDisposed)
                return Rectangle.Empty;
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
        static Image GetImage(string name) {
            return ResourceImageHelper.CreateImageFromResources(string.Format("XtraReportsDemos.Resources.AI.{0}.png", name), typeof(AIReportDesignerForm).Assembly);
        }

        sealed class ThemedGuideInfo : GuideInfo {
            public Image LightImage { get; set; }
            public Image DarkImage { get; set; }

            public void UpdateImage(bool isDark) {
                Image = isDark ? DarkImage : LightImage;
            }
        }
    }
}
