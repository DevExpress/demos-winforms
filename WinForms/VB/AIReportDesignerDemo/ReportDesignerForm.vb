Imports DevExpress.Utils
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.XtraBars
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports System
Imports System.ComponentModel.Design
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.AIIntegration.WinForms.Reporting
Imports DevExpress.DXperience.Demos
Imports DevExpress.LookAndFeel
Imports DevExpress.Skins
Imports DevExpress.Utils.Extensions
Imports DevExpress.Utils.Frames
Imports DevExpress.Utils.VisualEffects
Imports DevExpress.XtraEditors
Imports DevExpress.XtraReports.Design

Namespace DevExpress.AI.ReportDesigner.Demo

    Public Partial Class ReportDesignerForm
        Inherits DevExpress.XtraBars.Ribbon.RibbonForm

        Const TroubleshooterTitle As String = "Report Troubleshooting"

        Const OptimizerTitle As String = "Report Optimization"

        Const TroubleshooterGuideDescription As String = "An AI assistant can detect report layout issues. Review and apply suggested fixes."

        Const OptimizerGuideDescription As String = "An AI assistant can improve report structure and formatting."

        Const LearnMoreLink As String = "<href=https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting>Learn More</href>"

        Private ReadOnly guides As DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.ThemedGuideInfo()

        Private ReadOnly guideController As DevExpress.DXperience.Demos.GuideController

        Public Sub New()
            Me.InitializeComponent()
#If NET
            behaviorManager1.Attach<ReportModifyBehavior>(reportDesigner1);
#End If
            Me.Icon = Me.LoadDefaultIcon()
            Me.guides = {Me.CreateGuide("Troubleshooter", DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.TroubleshooterGuideDescription, "AITroubleshooterGuide"), Me.CreateGuide("Optimizer", DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.OptimizerGuideDescription, "AIOptimizerGuide")}
            Me.guideController = New DevExpress.DXperience.Demos.GuideController(Me, Me.guides)
            AddHandler Me.LookAndFeel.StyleChanged, AddressOf Me.OnLookAndFeelStyleChanged
            AddHandler Disposed, Sub(s, e)
                Me.guideController.Dispose()
                For Each guide In Me.guides
                    guide.DisposeImages()
                Next
            End Sub
        End Sub

        Friend Shared Function ShowStartScreen() As Boolean
            Using form = New DevExpress.XtraEditors.XtraForm With {.Text = "AI-powered Report Designer", .StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen}
                Dim gallery = New DevExpress.DXperience.Demos.FeatureGalleryControl With {.Dock = System.Windows.Forms.DockStyle.Top}
                Dim scrollPanel = New System.Windows.Forms.Panel With {.Dock = System.Windows.Forms.DockStyle.Fill, .AutoScroll = True}
                Dim buttonPanel = New System.Windows.Forms.FlowLayoutPanel With {.Dock = System.Windows.Forms.DockStyle.Bottom, .AutoSize = True, .Padding = New System.Windows.Forms.Padding(12)}
                Dim runButton = New DevExpress.XtraEditors.SimpleButton With {.Text = "Run Report Designer", .AutoSize = True, .DialogResult = System.Windows.Forms.DialogResult.OK}
                form.SuspendLayout()
                form.AutoScaleDimensions = New System.Drawing.SizeF(96F, 96F)
                form.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
                scrollPanel.Controls.Add(gallery)
                buttonPanel.Controls.Add(runButton)
                form.Controls.Add(scrollPanel)
                form.Controls.Add(buttonPanel)
                form.AcceptButton = runButton
                form.ClientSize = New System.Drawing.Size(640, 320)
                form.ResumeLayout(False)
                AddHandler form.Shown, Sub(s, e)
                    Dim skin = DevExpress.Skins.CommonSkins.GetSkin(form.LookAndFeel)
                    scrollPanel.BackColor = skin.TranslateColor(System.Drawing.SystemColors.Window)
                    gallery.UpdateThemeColors(scrollPanel.BackColor, skin.TranslateColor(System.Drawing.SystemColors.WindowText))
                    gallery.InitializeGallery({New DevExpress.DXperience.Demos.FeatureTileInfo With {.Caption = DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.TroubleshooterTitle, .Description = "Use an AI Assistant to troubleshoot report design-related issues: apply fixes automatically or review suggestions manually." & Global.Microsoft.VisualBasic.Constants.vbCrLf & DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.LearnMoreLink}, New DevExpress.DXperience.Demos.FeatureTileInfo With {.Caption = DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.OptimizerTitle, .Description = "Use an AI Assistant to optimize report design and generate cleaner, more consistent layouts (with fewer redundant elements and styles)." & Global.Microsoft.VisualBasic.Constants.vbCrLf & DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.LearnMoreLink}})
                End Sub
                Return form.ShowDialog() = System.Windows.Forms.DialogResult.OK
            End Using
        End Function

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e)
            Me.reportDesigner1.OpenReport(New XtraReportsDemos.NorthwindTraders.InvoiceReport())
        End Sub

        Protected Overrides Sub OnShown(ByVal e As System.EventArgs)
            MyBase.OnShown(e)
            Me.UpdateGuideImages()
            Me.guideController.ShowGuides()
        End Sub

        Private Sub OnLookAndFeelStyleChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Me.UpdateGuideImages()
            Me.guideController.RefreshCurrentGuide()
        End Sub

        Private Sub UpdateGuideImages()
            Dim isDark As Boolean = DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.IsDarkTheme(Me.LookAndFeel)
            For Each guide In Me.guides
                guide.UpdateImage(isDark)
            Next
        End Sub

        Private Shared Function IsDarkTheme(ByVal lookAndFeel As DevExpress.LookAndFeel.UserLookAndFeel) As Boolean
            If lookAndFeel.ActiveStyle <> DevExpress.LookAndFeel.ActiveLookAndFeelStyle.Skin Then Return False
            Dim defaultPalette = DevExpress.Skins.CommonSkins.GetSkin(CType((lookAndFeel), DevExpress.Skins.ISkinProvider)).SvgPalettes(DevExpress.Skins.Skin.DefaultSkinPaletteName)
            Dim palette = If(defaultPalette?.CustomPalette, defaultPalette)
            If palette Is Nothing Then Return DevExpress.Utils.Frames.FrameHelper.IsDarkSkin(lookAndFeel)
            Dim paletteColor = If(palette("Paint High"), palette("Edit Background 0"))
            If paletteColor Is Nothing Then Return DevExpress.Utils.Frames.FrameHelper.IsDarkSkin(lookAndFeel)
            Return paletteColor.Value.R < 120 AndAlso paletteColor.Value.G < 120 AndAlso paletteColor.Value.B < 120
        End Function

        Private Function CreateGuide(ByVal title As String, ByVal description As String, ByVal imageName As String) As ThemedGuideInfo
            Return New DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.ThemedGuideInfo With {.Title = title, .Description = description, .LightImage = DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.GetResourceImage(imageName), .DarkImage = DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm.GetResourceImage(imageName & "Dark"), .Location = DevExpress.Utils.VisualEffects.GuideFlyoutLocation.Right, .GetTargetScreenBounds = AddressOf Me.FindAISmartTagBounds}
        End Function

        Private Shared Function GetResourceImage(ByVal name As String) As Image
            Return DevExpress.Utils.ResourceImageHelper.CreateImageFromResources("DevExpress.AI.ReportDesigner.Demo.Resources." & name & ".png", GetType(DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm).Assembly)
        End Function

        Private Function FindAISmartTagBounds() As Rectangle
            Dim panel = Me.reportDesigner1.ActiveDesignPanel
            If panel Is Nothing OrElse panel.IsDisposed Then Return System.Drawing.Rectangle.Empty
            Dim host = panel.GetService(Of System.ComponentModel.Design.IDesignerHost)()
            Dim selection = CType(host.GetService(GetType(System.ComponentModel.Design.ISelectionService)), System.ComponentModel.Design.ISelectionService)
            If selection.PrimarySelection IsNot panel.Report Then selection.SetSelectedComponents({panel.Report})
            Dim selectionUI = CType(host.GetService(GetType(DevExpress.XtraReports.Design.FrameSelectionUIService)), DevExpress.XtraReports.Design.FrameSelectionUIService)
            Dim smartTag = selectionUI.SelectionItems.OfType(Of DevExpress.XtraReports.Design.SmartTagSelectionItem)().FirstOrDefault(Function(x) x.Control Is panel.Report)
            Return If(smartTag?.GetItemScreenBounds("AISmartTagButton"), System.Drawing.Rectangle.Empty)
        End Function

        Private Function LoadDefaultIcon() As Icon
            Dim assembly = GetType(DevExpress.AI.ReportDesigner.Demo.ReportDesignerForm).Assembly
            Return DevExpress.Utils.ResourceImageHelper.CreateIconFromResources(assembly.GetManifestResourceNames().First(Function(x) x.Contains("AppIcon.ico")), assembly)
        End Function

        Private NotInheritable Class ThemedGuideInfo
            Inherits DevExpress.DXperience.Demos.GuideInfo

            Public Property LightImage As Image

            Public Property DarkImage As Image

            Public Sub UpdateImage(ByVal isDark As Boolean)
                Me.Image = If(isDark, Me.DarkImage, Me.LightImage)
            End Sub

            Public Sub DisposeImages()
                Me.LightImage?.Dispose()
                Me.DarkImage?.Dispose()
            End Sub
        End Class
    End Class
End Namespace
