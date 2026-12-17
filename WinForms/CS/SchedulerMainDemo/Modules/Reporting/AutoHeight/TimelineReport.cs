using System;
using System.ComponentModel;
using DevExpress.XtraScheduler.Reporting;

namespace DevExpress.XtraScheduler.Demos.Reporting.AutoHeight
{
	/// <summary>
	/// Summary description for Report.
	/// </summary>
    public partial class TimelineReport : XtraSchedulerReport, IAutoHeightReport {


        public TimelineReport() {

            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]   
        public int VisibleResourceCount {
            get { return reportTimelineView1.VisibleResourceCount; }
            set { reportTimelineView1.VisibleResourceCount = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ControlContentLayoutType CellsLayoutType { get { return timelineCells.VerticalLayoutType; } set { timelineCells.VerticalLayoutType = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float CellsHeight { get { return timelineCells.HeightF; } set { timelineCells.HeightF = value; } }        
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CellsCanShrink { get { return timelineCells.CanShrink; } set { timelineCells.CanShrink = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CellsCanGrow { get { return timelineCells.CanGrow; } set { timelineCells.CanGrow = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CompressWeekend { get { return false; } set { } }
    }
}
