Imports System
Imports DevExpress.IconLibrary
Imports System.ComponentModel
Imports System.Drawing
Imports DevExpress.XtraEditors
Imports DevExpress.XtraPrinting.Preview

Namespace DevExpress.DevAV

    Public Partial Class ReportPreviewControl
        Inherits XtraUserControl

        Public Sub New()
            InitializeComponent()
            printPreviewBarItemWholePage.Glyph = Nothing
            printPreviewBarItemScale.Glyph = Nothing
            printPreviewBarItemMultiplePages.Glyph = Nothing
            printPreviewBarItemWholePage.ImageOptions.ImageUri.Uri = Icons.Scale
            printPreviewBarItemMultiplePages.ImageOptions.ImageUri.Uri = Icons.DocumentCopy
            printPreviewBarItemScale.ImageOptions.ImageUri.Uri = Icons.ExpandView
        End Sub

        Public ReadOnly Property DocumentViewer As DocumentViewer
            Get
                Return documentViewerCore
            End Get
        End Property

        Protected Overrides Sub OnLoad(ByVal e As EventArgs)
            MyBase.OnLoad(e)
            DocumentViewer.BackColor = GetControlColor(LookAndFeel)
            AddHandler LookAndFeel.StyleChanged, AddressOf LookAndFeel_StyleChanged
        End Sub

        Private Sub LookAndFeel_StyleChanged(ByVal sender As Object, ByVal e As EventArgs)
            DocumentViewer.BackColor = GetControlColor(LookAndFeel)
        End Sub

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(False)>
        Public Property DocumentSource As Object
            Get
                Return documentViewerCore.DocumentSource
            End Get

            Set(ByVal value As Object)
                If Not ReferenceEquals(documentViewerCore.DocumentSource, value) Then
                    documentViewerCore.DocumentSource = value
                End If
            End Set
        End Property
    End Class
End Namespace
