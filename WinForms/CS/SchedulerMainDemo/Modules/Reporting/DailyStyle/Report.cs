using System;
using System.ComponentModel;
using DevExpress.XtraScheduler.Reporting;

namespace DevExpress.XtraScheduler.Demos.Reporting.DailyStyle
{
	/// <summary>
	/// Summary description for Report.
	/// </summary>
	public partial class Report : XtraSchedulerReport {

		public Report() {

			InitializeComponent();
		}
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SchedulerGroupType GroupType { get { return this.reportDayView1.GroupType; } set { this.reportDayView1.GroupType = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int VisibleResourceCount { get { return this.reportDayView1.VisibleResourceCount; } set { this.reportDayView1.VisibleResourceCount = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TimeSpan TimeScale { get { return this.dayViewTimeCells1.TimeScale; } set { this.dayViewTimeCells1.TimeScale = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TimeOfDayInterval VisibleTime { get { return this.dayViewTimeCells1.VisibleTime; } set { this.dayViewTimeCells1.VisibleTime = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool PrintAllAppointments { get { return dayViewTimeCells1.ExtraCells.Visible; } set { dayViewTimeCells1.ExtraCells.Visible = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int VisibleDayCount { get { return this.reportDayView1.VisibleDayCount; } set { this.reportDayView1.VisibleDayCount = value; } }
	}
}
