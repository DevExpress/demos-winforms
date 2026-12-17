Imports DevExpress.AIIntegration.WinForms
#If NET
using DevExpress.AIIntegration.WinForms.Chat;
#End If
Imports DevExpress.DXperience.Demos
Imports DevExpress.XtraEditors

Namespace DevExpress.AI.Demos

    Public Partial Class AITutorialControl
        Inherits TutorialControlBase

        Protected Overrides Sub OnLookAndFeelChanged()
            MyBase.OnLookAndFeelChanged()
            UpdatePaddings()
        End Sub

        Protected Overrides Sub DoDpiChangeAfterParent()
            MyBase.DoDpiChangeAfterParent()
            UpdatePaddings()
        End Sub

        Protected Overrides Sub DoShow()
            MyBase.DoShow()
            UpdatePaddings()
#If NET
            (RibbonMenuManager as AIRibbonMenuManager)?.ShowChatCommands(ChatControl);
#End If
        End Sub

        Protected Overrides Sub DoHide()
#If NET
            (RibbonMenuManager as AIRibbonMenuManager)?.HideChatCommands(ChatControl);
#End If
            MyBase.DoHide()
        End Sub

#If NET
        // The chat that the ribbon's chat commands (Clear Chat) apply to while this module is shown.
        protected virtual AIChatControl ChatControl => null;
#End If
        Protected Overridable Sub UpdatePaddings()
        End Sub

        Protected Sub UpdateTopSpacings(ByVal layoutControlItem As XtraLayout.LayoutControlItem, ByVal roundedPanelOffset As Integer)
            layoutControlItem.Spacing = New XtraLayout.Utils.Padding(layoutControlItem.Spacing.Left, layoutControlItem.Spacing.Right, -roundedPanelOffset, layoutControlItem.Spacing.Bottom)
        End Sub

        Protected Overrides ReadOnly Property UseRoundedPanel As Boolean?
            Get
                Return False
            End Get
        End Property

        Protected Sub OnOperationFailed(ByVal sender As Object, ByVal e As AIOperationFailedEventArgs)
            Dim options = New XtraMessageBoxArgs(Nothing, e.Exception.Message, "AI Service Error", New System.Windows.Forms.DialogResult() {System.Windows.Forms.DialogResult.OK}, Nothing, 0)
            AddHandler options.Showing, AddressOf Options_Showing
            options.Appearance.TextOptions.HAlignment = Utils.HorzAlignment.Center
            XtraMessageBox.Show(options)
        End Sub

        Private Sub Options_Showing(ByVal sender As Object, ByVal e As XtraMessageShowingArgs)
            e.MessageBoxForm.MaximumSize = New System.Drawing.Size(600, 600)
        End Sub
    End Class
End Namespace
