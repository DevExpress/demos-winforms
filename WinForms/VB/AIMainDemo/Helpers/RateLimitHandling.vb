Imports System
Imports System.ClientModel.Primitives
Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports DevExpress.XtraBars.Ribbon

Namespace DevExpress.AI.Demos

    'WA for https://github.com/Azure/azure-sdk-for-net/issues/45618
    Friend Class PromoteHttpStatusErrorsPipelineTransport
        Inherits HttpClientPipelineTransport

        Protected Overrides Sub OnReceivedResponse(ByVal message As PipelineMessage, ByVal httpResponse As HttpResponseMessage)
            ' 429 (Too Many Requests) is retried by RateLimitRetryPolicy
            If Not httpResponse.IsSuccessStatusCode AndAlso CInt(httpResponse.StatusCode) <> 429 Then Throw New HttpRequestException("HTTP request failed with status code: " & httpResponse.StatusCode)
            MyBase.OnReceivedResponse(message, httpResponse)
        End Sub
    End Class

    Friend Class RateLimitRetryPolicy
        Inherits ClientRetryPolicy

        Private NotInheritable Class TryCountKey
        End Class

        Private NotInheritable Class AlreadyWaitedKey
        End Class

        ' Not async itself: the VB version of the demo cannot declare an Async Function that returns ValueTask
        Protected Overrides Function ShouldRetryAsync(ByVal message As PipelineMessage, ByVal exception As Exception) As ValueTask(Of Boolean)
            Return New ValueTask(Of Boolean)(ShouldRetryCoreAsync(message, exception))
        End Function

        Private Async Function ShouldRetryCoreAsync(ByVal message As PipelineMessage, ByVal exception As Exception) As Task(Of Boolean)
            If Not Await MyBase.ShouldRetryAsync(message, exception) Then Return False
            If message.Response Is Nothing OrElse message.Response.Status <> 429 Then Return True
            ' Waits here instead of the base WaitAsync so that the user can cancel the wait
            Dim delay As TimeSpan = MyBase.GetNextDelay(message, NextTryCount(message))
            If Not Await TryWaitAsync(delay, message.CancellationToken) Then Throw New OperationCanceledException("The request was canceled by the user.")
            message.SetProperty(GetType(AlreadyWaitedKey), True)
            Return True
        End Function

        Protected Overrides Function GetNextDelay(ByVal message As PipelineMessage, ByVal tryCount As Integer) As TimeSpan
            Dim waited As Object = Nothing
            If message.TryGetProperty(GetType(AlreadyWaitedKey), waited) AndAlso CBool(waited) Then
                message.SetProperty(GetType(AlreadyWaitedKey), False)
                Return TimeSpan.Zero
            End If

            Return MyBase.GetNextDelay(message, tryCount)
        End Function

        Private Shared Function NextTryCount(ByVal message As PipelineMessage) As Integer
            Dim value As Object = Nothing
            Dim tryCount As Integer = If(message.TryGetProperty(GetType(TryCountKey), value), CInt(value) + 1, 1)
            message.SetProperty(GetType(TryCountKey), tryCount)
            Return tryCount
        End Function
    End Class

    Friend Module RateLimitMessage

        Private ReadOnly pendingRequests As List(Of TaskCompletionSource(Of Boolean)) = New List(Of TaskCompletionSource(Of Boolean))()

        Private message As RibbonMessageArgs

        Private retryTime As Date

        Public Property Owner As RibbonForm

        Public Async Function TryWaitAsync(ByVal delay As TimeSpan, ByVal cancellationToken As CancellationToken) As Task(Of Boolean)
            Dim owner = RateLimitMessage.Owner
            Dim request = New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            If owner Is Nothing OrElse Not TryInvoke(owner, Sub() AddRequest(owner, request, Date.UtcNow + delay)) Then
                Await Task.Delay(delay, cancellationToken)
                Return True
            End If

            Try
                Dim delayTask = Task.Delay(delay, cancellationToken)
                If Await Task.WhenAny(request.Task, delayTask) Is request.Task Then Return request.Task.Result
                Await delayTask
                Return True
            Finally
                TryInvoke(owner, Sub() RemoveRequest(owner, request))
            End Try
        End Function

        Private Function TryInvoke(ByVal owner As Form, ByVal action As Action) As Boolean
            If owner.IsDisposed OrElse Not owner.IsHandleCreated Then Return False
            If Not owner.InvokeRequired Then
                action()
                Return True
            End If

            Try
                owner.BeginInvoke(action)
                Return True
            Catch __unusedInvalidOperationException1__ As InvalidOperationException
                Return False
            End Try
        End Function

        Private Sub AddRequest(ByVal owner As RibbonForm, ByVal request As TaskCompletionSource(Of Boolean), ByVal requestRetryTime As Date)
            pendingRequests.Add(request)
            If IsShown(owner) AndAlso requestRetryTime <= retryTime.AddSeconds(1) Then Return
            retryTime = requestRetryTime
            Show(owner)
        End Sub

        Private Sub RemoveRequest(ByVal owner As RibbonForm, ByVal request As TaskCompletionSource(Of Boolean))
            pendingRequests.Remove(request)
            If pendingRequests.Count = 0 Then Close(owner)
        End Sub

        ' The close button removes the message from the ribbon, and the requests keep waiting
        Private Function IsShown(ByVal owner As RibbonForm) As Boolean
            Return message IsNot Nothing AndAlso owner.Ribbon.Messages.ContainsKey(message)
        End Function

        Private Sub Show(ByVal owner As RibbonForm)
            Close(owner)
            Dim ribbon = owner.Ribbon
            Dim seconds As Integer = Math.Max(1, CInt(Math.Ceiling((retryTime - Date.UtcNow).TotalSeconds)))
            Dim retryIn As String = If(seconds = 1, "in 1 second", $"in {seconds} seconds")
            Dim shownMessage = frmMain.CreateRibbonMessage($"You have reached the demo request limit. Your request will be retried automatically {retryIn}. <href=cancel>Cancel request</href>", "svgimages/icon%20builder/security_warningcircled1.svg", MessageBoxIcon.Error)
            message = shownMessage
            ribbon.ShowMessage(shownMessage)
            Dim textItem = ribbon.Messages(shownMessage).TextItem
            textItem.AllowHtmlText = Utils.DefaultBoolean.True
            AddHandler textItem.HyperlinkClick, Sub(s, e) CancelRequests(owner)
        End Sub

        Private Sub Close(ByVal owner As RibbonForm)
            If IsShown(owner) Then owner.Ribbon.CloseMessage(message, DialogResult.None)
            message = Nothing
        End Sub

        Private Sub CancelRequests(ByVal owner As RibbonForm)
            For Each request In pendingRequests.ToArray()
                request.TrySetResult(False)
            Next

            Call pendingRequests.Clear()
            Close(owner)
        End Sub
    End Module
End Namespace
