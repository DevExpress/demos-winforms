Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports DevExpress.AI.Demos.Properties
Imports DevExpress.DXperience.Demos
Imports DevExpress.Skins
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraSplashScreen
Imports DevExpress.XtraWaitForm

Namespace DevExpress.AI.Demos

    Public Partial Class ReportDesignerAIModule
        Inherits DevExpress.AI.Demos.AITutorialControl

        Private isUpdatingGalleryHeight As Boolean

        Public Sub New()
            Me.InitializeComponent()
            AddHandler Me.contentPanel.SizeChanged, AddressOf Me.ContentPanel_SizeChanged
            AddHandler Me.gallery.SizeChanged, AddressOf Me.Gallery_SizeChanged
        End Sub

        Protected Overrides Sub OnFirstLoad()
            MyBase.OnFirstLoad()
            Me.btnRunDesigner.Padding = New System.Windows.Forms.Padding(Me.Scale(24), Me.Scale(6), Me.Scale(24), Me.Scale(6))
            Me.UpdateThemeColors()
            Me.gallery.InitializeGallery(Me.GetFeatureInfos())
            Me.UpdateGalleryHeight()
        End Sub

        Private Overloads Function Scale(ByVal value As Integer) As Integer
            Return CInt(System.Math.Round(value * Me.DeviceDpi / 96R))
        End Function

        Private Function GetFeatureInfos() As IEnumerable(Of DevExpress.DXperience.Demos.FeatureTileInfo)
            Return {DevExpress.AI.Demos.ReportDesignerAIModule.CreateFeatureInfo("Localization", "Use AI-powered localization to translate report content to a different language with a single click.", "https://docs.devexpress.com/XtraReports/405435"), DevExpress.AI.Demos.ReportDesignerAIModule.CreateFeatureInfo("Report Creation", "Run the Report Wizard to generate a new report layout based on a natural language prompt.", "https://docs.devexpress.com/XtraReports/405460"), DevExpress.AI.Demos.ReportDesignerAIModule.CreateFeatureInfo("Report Modification", "Chat with an AI Assistant to make adjustments to your report layout (available for .NET 8+).", "https://docs.devexpress.com/XtraReports/405498"), DevExpress.AI.Demos.ReportDesignerAIModule.CreateFeatureInfo("Test Data Preview", "Preview your report with AI-generated test data before connecting to a live source.", "https://docs.devexpress.com/XtraReports/405566"), DevExpress.AI.Demos.ReportDesignerAIModule.CreateFeatureInfo("Prompt-to-Expression", "Generate a data binding expression or a filter condition based on a natural language prompt.", "https://docs.devexpress.com/XtraReports/405646"), DevExpress.AI.Demos.ReportDesignerAIModule.CreateFeatureInfo("Report Troubleshooting", "Use an AI Assistant to troubleshoot report design-related issues: apply fixes automatically or review suggestions manually.", "https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting"), DevExpress.AI.Demos.ReportDesignerAIModule.CreateFeatureInfo("Report Optimization", "Use an AI Assistant to optimize report design and generate cleaner, more consistent layouts (with fewer redundant elements and styles).", "https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting")}
        End Function

        Private Shared Function CreateFeatureInfo(ByVal caption As String, ByVal description As String, ByVal link As String) As FeatureTileInfo
            Return New DevExpress.DXperience.Demos.FeatureTileInfo With {.Caption = caption, .Description = String.Format("{0}" & Global.Microsoft.VisualBasic.Constants.vbCrLf & "<href={1}>Learn More</href>", description, link)}
        End Function

        Private Sub runDesignerBtn_Click(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim size = New System.Drawing.Size()
            Using form = New DevExpress.XtraWaitForm.DemoWaitForm()
                size = form.Size
            End Using

            Dim waitFormLocation As System.Drawing.Point = Me.contentPanel.PointToScreen(New System.Drawing.Point((Me.Width - size.Width) \ 2, (Me.Height - size.Height) \ 2))
            Call DevExpress.XtraSplashScreen.SplashScreenManager.ShowForm(Me, GetType(DevExpress.XtraWaitForm.DemoWaitForm), True, False, DevExpress.XtraSplashScreen.SplashFormStartPosition.Manual, waitFormLocation)
            Using report As DevExpress.XtraReports.UI.XtraReport = Me.CreateReport()
                Using form As DevExpress.AI.Demos.ReportDesignerForm = New DevExpress.AI.Demos.ReportDesignerForm()
                    form.WindowState = System.Windows.Forms.FormWindowState.Maximized
                    form.OpenReport(report)
                    AddHandler form.Load, Sub(s, args) DevExpress.XtraSplashScreen.SplashScreenManager.CloseForm(False)
                    form.ShowDialog()
                End Using
            End Using
        End Sub

        Protected Overridable Function CreateReport() As XtraReport
            Return New XtraReportsDemos.NorthwindTraders.InvoiceReport()
        End Function

        Protected Overrides Sub OnLookAndFeelChanged()
            MyBase.OnLookAndFeelChanged()
            Me.UpdateThemeColors()
        End Sub

        Private Sub UpdateThemeColors()
            Dim skin = DevExpress.Skins.CommonSkins.GetSkin(Me.LookAndFeel)
            Dim windowColor = skin.TranslateColor(System.Drawing.SystemColors.Window)
            Dim windowTextColor = skin.TranslateColor(System.Drawing.SystemColors.WindowText)
            Me.contentPanel.BackColor = windowColor
            Me.galleryContainerPanel.BackColor = windowColor
            Me.gallery.UpdateThemeColors(windowColor, windowTextColor)
            Me.lblTitle.Appearance.ForeColor = windowTextColor
            Me.lblTitle.Appearance.Options.UseForeColor = True
        End Sub

        Private Sub ContentPanel_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Me.UpdateGalleryHeight()
        End Sub

        Private Sub Gallery_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Me.UpdateGalleryHeight()
        End Sub

        Private Sub UpdateGalleryHeight()
            If Me.isUpdatingGalleryHeight OrElse Me.contentPanel.ClientSize.Width = 0 Then Return
            Dim availableHeight As Integer = Me.contentPanel.ClientSize.Height - Me.contentPanel.Padding.Vertical - Me.lblTitle.Height - Me.buttonPanel.Height
            Dim galleryHeight As Integer = System.Math.Min(Me.gallery.Height, System.Math.Max(0, availableHeight))
            If Me.galleryContainerPanel.Height = galleryHeight Then Return
            Me.isUpdatingGalleryHeight = True
            Try
                Me.galleryContainerPanel.Height = galleryHeight
            Finally
                Me.isUpdatingGalleryHeight = False
            End Try
        End Sub
    End Class
End Namespace
