Imports System
Imports System.ClientModel
Imports System.ClientModel.Primitives
Imports DevExpress.Data.Utils
Imports OpenAI

Namespace DevExpress.AI.Demos

    Friend Module AzureOpenAIConnection

        Public Const EndpointVariableName As String = "AZURE_OPENAI_ENDPOINT"

        Public Const ApiKeyVariableName As String = "AZURE_OPENAI_API_KEY"

        Const V1Path As String = "/openai/v1"

        Private ReadOnly Property Endpoint As String
            Get
                Dim url As String = DevExpress.AI.Demos.AzureOpenAIConnection.GetEnvironmentValueOrDefault(CStr((DevExpress.AI.Demos.AzureOpenAIConnection.EndpointVariableName)), CStr(("https://api.devexpress.com/demo-openai"))).TrimEnd("/"c)
                If url.EndsWith(DevExpress.AI.Demos.AzureOpenAIConnection.V1Path, System.StringComparison.OrdinalIgnoreCase) Then url = url.Substring(0, url.Length - DevExpress.AI.Demos.AzureOpenAIConnection.V1Path.Length)
                Return url
            End Get
        End Property

        Private ReadOnly Property ApiKey As String
            Get
                Return DevExpress.AI.Demos.AzureOpenAIConnection.GetEnvironmentValueOrDefault(DevExpress.AI.Demos.AzureOpenAIConnection.ApiKeyVariableName, "DEMO")
            End Get
        End Property

        Public Function CreateClient(ByVal transport As System.ClientModel.Primitives.PipelineTransport, ByVal Optional retryPolicy As System.ClientModel.Primitives.PipelinePolicy = Nothing) As OpenAIClient
            Return New OpenAI.OpenAIClient(New System.ClientModel.ApiKeyCredential(DevExpress.AI.Demos.AzureOpenAIConnection.ApiKey), New OpenAI.OpenAIClientOptions() With {.Endpoint = New System.Uri(DevExpress.AI.Demos.AzureOpenAIConnection.Endpoint & DevExpress.AI.Demos.AzureOpenAIConnection.V1Path), .Transport = transport, .RetryPolicy = retryPolicy})
        End Function

        Public Sub ExportToProcessEnvironment()
            Call DevExpress.Data.Utils.SafeEnvironment.SetEnvironmentVariable(DevExpress.AI.Demos.AzureOpenAIConnection.EndpointVariableName, DevExpress.AI.Demos.AzureOpenAIConnection.Endpoint, System.EnvironmentVariableTarget.Process)
            Call DevExpress.Data.Utils.SafeEnvironment.SetEnvironmentVariable(DevExpress.AI.Demos.AzureOpenAIConnection.ApiKeyVariableName, DevExpress.AI.Demos.AzureOpenAIConnection.ApiKey, System.EnvironmentVariableTarget.Process)
        End Sub

        Private Function GetEnvironmentValueOrDefault(ByVal variableName As String, ByVal defaultValue As String) As String
            Dim value As String = DevExpress.Data.Utils.SafeEnvironment.GetEnvironmentVariable(variableName, System.EnvironmentVariableTarget.User)
            Return If(String.IsNullOrEmpty(value), defaultValue, value)
        End Function
    End Module
End Namespace
