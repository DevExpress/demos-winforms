Imports System
Imports System.Collections.Generic
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.Linq
Imports DevExpress.AI.Demos.Properties
Imports DevExpress.AIIntegration.WinForms.Reporting.Internal
Imports DevExpress.DXperience.Demos
Imports DevExpress.LookAndFeel
Imports DevExpress.Skins
Imports DevExpress.Utils.Extensions
Imports DevExpress.Utils.Frames
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraReports.Design
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.UserDesigner

Namespace DevExpress.AI.Demos

    Public Partial Class ReportDesignerForm
        Inherits RibbonForm

        Private ReadOnly guides As GuideInfo()

        Private ReadOnly guideController As GuideController

        Public Sub New()
            InitializeComponent()
            guides = GetGuides()
            guideController = New GuideController(Me, guides)
            AddHandler LookAndFeel.StyleChanged, AddressOf OnLookAndFeelStyleChanged
#If NET
            behaviorManager1.Attach<DevExpress.AIIntegration.WinForms.Reporting.ReportModifyBehavior>(reportDesigner1);
#End If
        End Sub

        Public ReadOnly Property ActiveXRDesignPanel As XRDesignPanel
            Get
                Return reportDesigner1.ActiveDesignPanel
            End Get
        End Property

        Public Sub OpenReport(ByVal report As XtraReport)
            reportDesigner1.OpenReport(report)
        End Sub

        Protected Overrides Sub OnLoad(ByVal e As EventArgs)
            MyBase.OnLoad(e)
            UpdateGuideImages()
            guideController.ShowGuides()
        End Sub

        Private Sub OnLookAndFeelStyleChanged(ByVal sender As Object, ByVal e As EventArgs)
            UpdateGuideImages()
            guideController.RefreshCurrentGuide()
        End Sub

        Private Sub UpdateGuideImages()
            Dim isDark As Boolean = IsDarkTheme(LookAndFeel)
            For Each guide In guides.OfType(Of ThemedGuideInfo)()
                guide.UpdateImage(isDark)
            Next
        End Sub

        Private Shared Function IsDarkTheme(ByVal lookAndFeel As UserLookAndFeel) As Boolean
            If lookAndFeel.ActiveStyle <> ActiveLookAndFeelStyle.Skin Then Return False
            Dim defaultPalette = CommonSkins.GetSkin(lookAndFeel).SvgPalettes(Skin.DefaultSkinPaletteName)
            Dim palette = If(defaultPalette?.CustomPalette, defaultPalette)
            If palette Is Nothing Then Return FrameHelper.IsDarkSkin(lookAndFeel)
            Dim paletteColor = If(palette("Paint High"), palette("Edit Background 0"))
            If paletteColor Is Nothing Then Return FrameHelper.IsDarkSkin(lookAndFeel)
            Return paletteColor.Value.R < 120 AndAlso paletteColor.Value.G < 120 AndAlso paletteColor.Value.B < 120
        End Function

        Private Function FindTestDataItem() As Object
            Return ribbonControl1.PageHeaderItemLinks.FirstOrDefault(Function(a) TypeOf a.Item Is TestDataSourceBarButtonItem)
        End Function

        Private Function GetGuides() As GuideInfo()
            Dim guides As List(Of GuideInfo) = New List(Of GuideInfo) From {New ThemedGuideInfo() With {.LightImage = Resources.ai_reports_localizationGuide, .DarkImage = Resources.ai_reports_localizationGuideDark, .Title = "Localization", .Description = "Use AI-powered localization to translate report content to a different language with a single click.", .Location = Utils.VisualEffects.GuideFlyoutLocation.Right, .GetTarget = AddressOf FindSmartTagControl}, New ThemedGuideInfo() With {.LightImage = Resources.ai_reports_wizardGuide, .DarkImage = Resources.ai_reports_wizardGuideDark, .Title = "Report Creation", .Description = "Run the Report Wizard to generate a new report layout based on a natural language prompt.", .Location = Utils.VisualEffects.GuideFlyoutLocation.Right, .GetTarget = Function() commandBarItem6}, New ThemedGuideInfo() With {.LightImage = Resources.ai_reports_expressionGuide, .DarkImage = Resources.ai_reports_expressionGuideDark, .Title = "Prompt-to-Expression", .Description = "Generate a data binding expression or a filter condition based on a natural language prompt.", .Location = Utils.VisualEffects.GuideFlyoutLocation.Right, .GetTarget = AddressOf FindSmartTagControl}, New ThemedGuideInfo() With {.LightImage = Resources.ai_reports_test_dataGuide, .DarkImage = Resources.ai_reports_test_dataGuideDark, .Title = "Test Data Preview", .Description = "Preview your report with AI-generated test data before connecting to a live source.", .Location = Utils.VisualEffects.GuideFlyoutLocation.Right, .GetTarget = AddressOf FindTestDataItem}, New ThemedGuideInfo() With {.LightImage = Resources.ai_reports_troubleshooterGuide, .DarkImage = Resources.ai_reports_troubleshooterGuideDark, .Title = "Troubleshooter", .Description = "An AI assistant can detect report layout issues. Review and apply suggested fixes.", .Location = Utils.VisualEffects.GuideFlyoutLocation.Right, .GetTargetScreenBounds = AddressOf FindAISmartTagBounds}, New ThemedGuideInfo() With {.LightImage = Resources.ai_reports_optimizerGuide, .DarkImage = Resources.ai_reports_optimizerGuideDark, .Title = "Optimizer", .Description = "An AI assistant can improve report structure and formatting.", .Location = Utils.VisualEffects.GuideFlyoutLocation.Right, .GetTargetScreenBounds = AddressOf FindAISmartTagBounds}}
#If NET
            guides.Add(new ThemedGuideInfo() {
                LightImage = Resources.ai_reports_chatGuide,
                DarkImage = Resources.ai_reports_chatGuideDark,
                Title = "Report Modification",
                Description = "Chat with an AI Assistant to make adjustments to your report layout.",
                Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Left,
                GetTarget = FindAIAssistantPanel
            });
#End If
            Return guides.ToArray()
        End Function

        Private Function FindAISmartTagBounds() As Rectangle
            Dim panel = reportDesigner1.ActiveDesignPanel
            Dim host = panel.GetService(Of IDesignerHost)()
            Dim selection = CType(host.GetService(GetType(ISelectionService)), ISelectionService)
            If selection.PrimarySelection IsNot panel.Report Then selection.SetSelectedComponents({panel.Report})
            Dim selectionUI = CType(host.GetService(GetType(FrameSelectionUIService)), FrameSelectionUIService)
            Dim smartTag = selectionUI.SelectionItems.OfType(Of SmartTagSelectionItem)().FirstOrDefault(Function(x) x.Control Is panel.Report)
            Return If(smartTag?.GetItemScreenBounds("AISmartTagButton"), Rectangle.Empty)
        End Function

        Private Function FindSmartTagControl() As Object
            Dim designer = TryCast(reportDesigner1.ActiveDesignPanel.GetService(Of IDesignerHost)().GetDesigner(reportDesigner1.ActiveDesignPanel.Report), ReportDesignerBase)
            Return designer.ReportFrame.CollectControls(Function(x) x.GetType().Name.Contains("CornerPanel")).FirstOrDefault()
        End Function

#If NET
        object FindAIAssistantPanel() {
            var aiAssistant = xrDesignDockManager1.Panels.Union(xrDesignDockManager1.RootPanels).FirstOrDefault(x => x.Text == "AI Assistant");
            xrDesignDockManager1.ActivePanel = aiAssistant;
            return aiAssistant;
        }
#End If
        Private NotInheritable Class ThemedGuideInfo
            Inherits GuideInfo

            Public Property LightImage As Image

            Public Property DarkImage As Image

            Public Sub UpdateImage(ByVal isDark As Boolean)
                Image = If(isDark, DarkImage, LightImage)
            End Sub
        End Class
    End Class
End Namespace
