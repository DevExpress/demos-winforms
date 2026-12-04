Imports DevExpress.DXperience.Demos

Namespace DevExpress.HTML.Demos

    Public Partial Class MessageViewModule
        Inherits TutorialControlBase

        Public Sub New()
            InitializeComponent()
        End Sub

        Protected Overrides ReadOnly Property TakeScreenDelay As Integer
            Get
                Return 2000
            End Get
        End Property
    End Class
End Namespace
