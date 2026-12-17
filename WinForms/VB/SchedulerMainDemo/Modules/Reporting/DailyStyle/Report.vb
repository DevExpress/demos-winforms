Imports System
Imports System.ComponentModel
Imports DevExpress.XtraScheduler.Reporting

Namespace DevExpress.XtraScheduler.Demos.Reporting.DailyStyle

    ''' <summary>
    ''' Summary description for Report.
    ''' </summary>
    Public Partial Class Report
        Inherits XtraSchedulerReport

        Public Sub New()
            InitializeComponent()
        End Sub

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property GroupType As SchedulerGroupType
            Get
                Return reportDayView1.GroupType
            End Get

            Set(ByVal value As SchedulerGroupType)
                reportDayView1.GroupType = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property VisibleResourceCount As Integer
            Get
                Return reportDayView1.VisibleResourceCount
            End Get

            Set(ByVal value As Integer)
                reportDayView1.VisibleResourceCount = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property TimeScale As TimeSpan
            Get
                Return dayViewTimeCells1.TimeScale
            End Get

            Set(ByVal value As TimeSpan)
                dayViewTimeCells1.TimeScale = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property VisibleTime As TimeOfDayInterval
            Get
                Return dayViewTimeCells1.VisibleTime
            End Get

            Set(ByVal value As TimeOfDayInterval)
                dayViewTimeCells1.VisibleTime = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property PrintAllAppointments As Boolean
            Get
                Return dayViewTimeCells1.ExtraCells.Visible
            End Get

            Set(ByVal value As Boolean)
                dayViewTimeCells1.ExtraCells.Visible = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property VisibleDayCount As Integer
            Get
                Return reportDayView1.VisibleDayCount
            End Get

            Set(ByVal value As Integer)
                reportDayView1.VisibleDayCount = value
            End Set
        End Property
    End Class
End Namespace
