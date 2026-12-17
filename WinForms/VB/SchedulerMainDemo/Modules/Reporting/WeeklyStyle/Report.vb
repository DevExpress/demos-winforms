Imports System.ComponentModel
Imports DevExpress.XtraScheduler.Reporting

Namespace DevExpress.XtraScheduler.Demos.Reporting.WeeklyStyle

    ''' <summary>
    ''' Summary description for Report.
    ''' </summary>
    Public Partial Class Report
        Inherits XtraSchedulerReport

        Public Sub New()
            InitializeComponent()
        End Sub

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property ResourceCount As Integer
            Get
                Return reportWeekView1.VisibleResourceCount
            End Get

            Set(ByVal value As Integer)
                reportWeekView1.VisibleResourceCount = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property ColumnCount As Integer
            Get
                Return reportWeekView1.VisibleWeekDayColumnCount
            End Get

            Set(ByVal value As Integer)
                If reportWeekView1.VisibleWeekDayColumnCount = value Then Return
                reportWeekView1.VisibleWeekDayColumnCount = value
                OnColumnCountChanged()
            End Set
        End Property

        Private Sub OnColumnCountChanged()
            If ColumnCount = 2 Then
                timeIntervalInfo1.PrintInColumn = PrintInColumnMode.Odd
                calendarControl1.PrintInColumn = PrintInColumnMode.Even
                timeIntervalInfo1.PrintContentMode = PrintContentMode.AllColumns
            Else
                timeIntervalInfo1.PrintInColumn = PrintInColumnMode.All
                calendarControl1.PrintInColumn = PrintInColumnMode.All
                timeIntervalInfo1.PrintContentMode = PrintContentMode.CurrentColumn
            End If
        End Sub
    End Class
End Namespace
