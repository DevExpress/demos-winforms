Imports System.Reflection

Namespace DevExpress.AI.Demos

    Public Partial Class PdfViewerAIModule
        Inherits AITutorialControl

        Public Sub New()
            AutoMergeRibbon = True
            InitializeComponent()
            pdfViewer1.CreateRibbon()
            Dim pdfStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DevExpress.AI.Demos.Data.PageContent.pdf")
            pdfViewer1.LoadDocument(pdfStream)
        End Sub
    End Class
End Namespace
