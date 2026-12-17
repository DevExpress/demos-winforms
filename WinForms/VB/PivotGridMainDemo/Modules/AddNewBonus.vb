Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace DevExpress.XtraPivotGrid.Demos.Modules

    Public Partial Class AddNewBonus
        Inherits XtraEditors.XtraForm

        Public Sub New()
            InitializeComponent()
        End Sub

        Private pivot As PivotGridControl

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property PivotGrid As PivotGridControl
            Get
                Return pivot
            End Get

            Set(ByVal value As PivotGridControl)
                pivot = value
            End Set
        End Property

        Const DuplicateBonusNameMessage As String = "A field with this name already exists. Specify a different name."

        Private Shared Function GetBonusFieldName(ByVal bonusName As String) As String
            Return "field_" & bonusName
        End Function

        Private Function IsBonusNameUnique(ByVal bonusName As String) As Boolean
            Dim fieldName As String = GetBonusFieldName(bonusName)
            For Each field As PivotGridField In PivotGrid.Fields
                If Equals(field.Name, fieldName) OrElse String.Equals(field.GetCaption(), bonusName, StringComparison.CurrentCultureIgnoreCase) Then Return False
            Next

            Return True
        End Function

        Private Function ValidateBonusName(ByVal bonusName As String) As Boolean
            Dim isEmpty As Boolean = String.IsNullOrWhiteSpace(bonusName)
            Dim isUnique As Boolean = isEmpty OrElse IsBonusNameUnique(bonusName)
            teBonusName.ErrorText = If(isUnique, String.Empty, DuplicateBonusNameMessage)
            buttonOK.Enabled = Not isEmpty AndAlso isUnique
            beExpression.Enabled = Not isEmpty AndAlso isUnique
            Return Not isEmpty AndAlso isUnique
        End Function

        Private Sub teBonusName_EditValueChanging(ByVal sender As Object, ByVal e As XtraEditors.Controls.ChangingEventArgs)
            ValidateBonusName(TryCast(e.NewValue, String))
        End Sub

        Private Function GetNewInvisibleBonusField() As PivotGridField
            Dim newBonusField As PivotGridField = New PivotGridField("", PivotArea.DataArea)
            newBonusField.Name = GetBonusFieldName(teBonusName.Text)
            newBonusField.Caption = teBonusName.Text
            newBonusField.Visible = False
            newBonusField.DataBinding = New ExpressionDataBinding(beExpression.Text)
            newBonusField.Options.ShowExpressionEditorMenu = True
            Return newBonusField
        End Function

        Private Sub beExpression_ButtonClick(ByVal sender As Object, ByVal e As XtraEditors.Controls.ButtonPressedEventArgs)
            If Not ValidateBonusName(teBonusName.Text) Then Return
            Dim newBonus As PivotGridField = GetNewInvisibleBonusField()
            PivotGrid.Fields.Add(newBonus)
            PivotGrid.ShowExpressionEditor(newBonus)
            beExpression.Text = CType(newBonus.DataBinding, ExpressionDataBinding).Expression
            PivotGrid.Fields.Remove(newBonus)
        End Sub

        Private Sub buttonOK_Click(ByVal sender As Object, ByVal e As EventArgs)
            If Not ValidateBonusName(teBonusName.Text) Then Return
            Dim newBonus As PivotGridField = GetNewInvisibleBonusField()
            newBonus.Visible = True
            newBonus.AreaIndex = PivotGrid.GetFieldsByArea(PivotArea.DataArea).Count
            newBonus.Tag = "removable"
            PivotGrid.Fields.Add(newBonus)
            teBonusName.Text = String.Empty
            buttonOK.Enabled = False
            beExpression.Text = String.Empty
            beExpression.Enabled = False
            DialogResult = DialogResult.OK
        End Sub
    End Class
End Namespace
