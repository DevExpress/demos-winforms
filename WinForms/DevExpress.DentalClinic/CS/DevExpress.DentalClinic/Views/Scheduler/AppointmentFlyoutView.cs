using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.DentalClinic.Model;

namespace DevExpress.DentalClinic.Views.Scheduler {
    public partial class AppointmentFlyoutView : UserControl {
        public AppointmentFlyoutView() {
            InitializeComponent();
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Appointment Appointment {
            get { return xpBindingSource1.DataSource as Appointment; }
            set { xpBindingSource1.DataSource = value; }
        }
    }
}
