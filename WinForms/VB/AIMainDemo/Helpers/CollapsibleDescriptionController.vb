Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports DevExpress.Utils
Imports DevExpress.Utils.Drawing
Imports DevExpress.Utils.Text
Imports DevExpress.XtraEditors

Namespace DevExpress.AI.Demos

    Friend Class CollapsibleDescriptionController

        Const ToggleLink As String = "toggleDescription"

        Private ReadOnly label As LabelControl

        Private isExpanded As Boolean

        Private description As String

        Private moduleContainer As Control

        Private basePadding As Padding

        Private isUpdatingLayout As Boolean

        Public Sub New(ByVal label As LabelControl)
            Me.label = label
            basePadding = label.Padding
            label.AutoSizeMode = LabelAutoSizeMode.Vertical
            AddHandler label.HyperlinkClick, Sub(s, e)
                If Not Equals(e.Link, ToggleLink) Then Return
                isExpanded = Not isExpanded
                UpdateText()
            End Sub
            AddHandler label.PaddingChanged, Sub(s, e)
                If isUpdatingLayout Then Return
                basePadding = label.Padding
                UpdateLayout()
            End Sub
            AddHandler label.SizeChanged, Sub(s, e) UpdateLayout()
            UpdateText()
        End Sub

        Public Sub ShowModule(ByVal moduleContainer As Control, ByVal description As String)
            Me.moduleContainer = moduleContainer
            Me.description = description
            UpdateText()
            Dim form = label.FindForm()
            If form IsNot Nothing AndAlso form.IsHandleCreated Then form.BeginInvoke(New Action(AddressOf Me.UpdateLayout))
        End Sub

        Private Sub UpdateText()
            textWidth = GetTextWidth()
            If String.IsNullOrEmpty(description) Then
                label.Text = description
                Return
            End If

            Dim text As String = description.Trim()
            If isExpanded Then
                label.Text = text & " " & CreateToggleLink("Show less")
                Return
            End If

            Dim firstParagraph As String = GetFirstParagraph(text)
            If Equals(firstParagraph, text) AndAlso FitsOneLine(text) Then
                label.Text = text
            Else
                label.Text = FitToOneLine(firstParagraph, " " & CreateToggleLink("Show more"))
            End If
        End Sub

        Private Shared Function CreateToggleLink(ByVal text As String) As String
            Return "<href=" & ToggleLink & ">" & text & "</href>"
        End Function

        Private Shared Function GetFirstParagraph(ByVal text As String) As String
            Dim [end] As Integer = text.IndexOfAny({Microsoft.VisualBasic.Strings.ChrW(13), Microsoft.VisualBasic.Strings.ChrW(10)})
            Return If([end] < 0, text, text.Substring(0, [end]))
        End Function

#Region "One-line collapsed text"
        Private textWidth As Integer

        Private Function GetTextWidth() As Integer
            Return label.ClientSize.Width - label.Padding.Horizontal
        End Function

        Private Function FitToOneLine(ByVal text As String, ByVal suffix As String) As String
            If FitsOneLine(text & suffix) Then Return text & suffix
            Dim wordEnds = GetWordEnds(text)
            Dim result As String = "…" & suffix
            Dim low As Integer = 0, high As Integer = wordEnds.Count - 1
            While low <= high
                Dim middle As Integer =(low + high) \ 2
                Dim candidate As String = CutHtml(text, wordEnds(middle)) & "…" & suffix
                If FitsOneLine(candidate) Then
                    result = candidate
                    low = middle + 1
                Else
                    high = middle - 1
                End If
            End While

            Return result
        End Function

        Private Function FitsOneLine(ByVal html As String) As Boolean
            If textWidth <= 0 OrElse Not label.IsHandleCreated Then Return True
            Using graphics = label.CreateGraphics()
                Using cache = New GraphicsCache(graphics)
                    Using appearance = CType(label.Appearance.Clone(), AppearanceObject)
                        appearance.TextOptions.WordWrap = WordWrap.Wrap
                        Dim lineHeight As Integer = StringPainter.Default.Calculate(cache, appearance, "Wg", textWidth).Bounds.Height
                        Return StringPainter.Default.Calculate(cache, appearance, html, textWidth).Bounds.Height <= lineHeight
                    End Using
                End Using
            End Using
        End Function

        Private Shared Function GetWordEnds(ByVal html As String) As List(Of Integer)
            Dim result = New List(Of Integer)()
            Dim inTag As Boolean = False
            For i As Integer = 0 To html.Length - 1
                If html(i) = "<"c Then
                    inTag = True
                ElseIf html(i) = ">"c Then
                    inTag = False
                ElseIf Not inTag AndAlso html(i) = " "c AndAlso i > 0 AndAlso html(i - 1) <> " "c Then
                    result.Add(i)
                End If
            Next

            Return result
        End Function

        Private Shared Function CutHtml(ByVal html As String, ByVal length As Integer) As String
            Dim result As String = html.Substring(0, length).TrimEnd(" "c, ","c, ";"c, ":"c, "."c)
            Dim opened As Integer = result.Split({"<b>"}, StringSplitOptions.None).Length
            Dim closed As Integer = result.Split({"</b>"}, StringSplitOptions.None).Length
            Return If(opened > closed, result & "</b>", result)
        End Function

#End Region
        Private Sub UpdateLayout()
            If isUpdatingLayout OrElse label.Parent Is Nothing Then Return
            isUpdatingLayout = True
            Try
                Dim left As Integer = basePadding.Left, right As Integer = basePadding.Right, cardGap As Integer = 0
                Dim card = FindModuleCard()
                If card IsNot Nothing Then
                    Dim cardBounds = label.Parent.RectangleToClient(card.RectangleToScreen(card.DisplayRectangle))
                    ' Without the rounded style (any skin but WXI) the display rectangle has no inset, so the base padding stays
                    Dim cardInset As Integer = cardBounds.Left - label.Left
                    If cardInset > 0 Then
                        left = cardInset
                        right = cardInset
                    End If

                    cardGap = Math.Max(0, label.Top - cardBounds.Bottom)
                End If

                Dim gap As Integer =(cardGap + basePadding.Top + basePadding.Bottom) \ 2
                Dim padding = New Padding(left, Math.Max(0, gap - cardGap), right, gap)
                If label.Padding <> padding Then label.Padding = padding
                If Not isExpanded AndAlso GetTextWidth() <> textWidth Then UpdateText()
            Finally
                isUpdatingLayout = False
            End Try
        End Sub

        Private Function FindModuleCard() As RoundedSkinPanel
            If moduleContainer Is Nothing Then Return Nothing
            Dim corner = New Point(moduleContainer.DisplayRectangle.Left, moduleContainer.DisplayRectangle.Bottom)
            Dim pending = New Queue(Of Control)()
            pending.Enqueue(moduleContainer)
            Dim panel As RoundedSkinPanel = Nothing
            While pending.Count > 0
                For Each child As Control In pending.Dequeue().Controls
                    If Not child.Visible Then Continue For
                    If CSharpImpl.__Assign(panel, TryCast(child, RoundedSkinPanel)) IsNot Nothing Then
                        Dim bounds = moduleContainer.RectangleToClient(panel.RectangleToScreen(panel.ClientRectangle))
                        If Math.Abs(bounds.Left - corner.X) <= 1 AndAlso Math.Abs(bounds.Bottom - corner.Y) <= 1 Then Return panel
                    End If

                    pending.Enqueue(child)
                Next
            End While

            Return Nothing
        End Function

        Private Class CSharpImpl

            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Class
End Namespace
