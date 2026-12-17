Imports System
Imports System.Windows.Forms
Imports DevExpress.Data.Utils
Imports DevExpress.XtraEditors

Namespace DevExpress.AI.Demos

    Friend Module AzureOpenAIConnectionInput

        Public Sub AskIfMissing()
            If Not IsDeveloperMode Then Return
            AskVariable(ApiKeyVariableName)
            AskVariable(EndpointVariableName)
        End Sub

        Private ReadOnly Property IsDeveloperMode As Boolean
            Get
                Return String.Equals(AssemblyInfo.Version, $"{AssemblyInfo.VersionShort}.0.0", StringComparison.InvariantCultureIgnoreCase)
            End Get
        End Property

        Private Sub AskVariable(ByVal variableName As String)
            If Not String.IsNullOrEmpty(SafeEnvironment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.User)) Then Return
            Dim value As String = XtraInputBox.Show($"Please enter {variableName} variable.", variableName, String.Empty)
            If String.IsNullOrEmpty(value) Then Call Application.Exit()
            SafeEnvironment.SetEnvironmentVariable(variableName, value, EnvironmentVariableTarget.User)
        End Sub
    End Module
End Namespace
