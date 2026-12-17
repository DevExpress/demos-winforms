using System;
using System.ComponentModel;
using DevExpress.XtraScheduler.Reporting;

namespace DevExpress.XtraScheduler.Demos.Reporting.VisibleWeekDays
{
	/// <summary>
	/// Summary description for Report.
	/// </summary>
    public partial class DayReport : XtraSchedulerReport, IVisibleWeekDaysReport {

        public DayReport() {

			InitializeComponent();
		}
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public WeekDays VisibleWeekDays {
            get { return this.dayViewTimeCells1.VisibleWeekDays; }
            set { this.dayViewTimeCells1.VisibleWeekDays = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int DayCount {
            get { return this.reportDayView1.VisibleDayCount; }
            set { this.reportDayView1.VisibleDayCount = value; }
        }
	}
}
