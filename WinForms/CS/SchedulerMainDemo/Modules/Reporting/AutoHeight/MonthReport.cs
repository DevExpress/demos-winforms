using System;
using System.ComponentModel;
using DevExpress.XtraScheduler.Reporting;

namespace DevExpress.XtraScheduler.Demos.Reporting.AutoHeight {
	/// <summary>
	/// Summary description for Report.
	/// </summary>
    public partial class MonthReport : XtraSchedulerReport, IAutoHeightReport {

        public MonthReport() {
            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CompressWeekend { get { return horizontalWeek.CompressWeekend; } set { horizontalWeek.CompressWeekend = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ControlContentLayoutType CellsLayoutType { get { return horizontalWeek.VerticalLayoutType; } set { horizontalWeek.VerticalLayoutType = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float CellsHeight { get { return horizontalWeek.HeightF; } set { horizontalWeek.HeightF = value; } }        
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CellsCanShrink { get { return horizontalWeek.CanShrink; } set { horizontalWeek.CanShrink = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CellsCanGrow { get { return horizontalWeek.CanGrow; } set { horizontalWeek.CanGrow = value; } }
	}
}
