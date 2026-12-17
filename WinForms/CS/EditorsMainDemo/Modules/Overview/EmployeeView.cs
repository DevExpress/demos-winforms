namespace DevExpress.XtraEditors.Demos.Modules.Overview {
    public partial class EmployeeView : TutorialControl {
        public EmployeeView() {
            InitializeComponent();
            StatusImageComboBoxEdit.Properties.Items.AddEnum<EmployeeStatus>();
            var prefixEdit = EditorHelpers.CreatePersonPrefixImageComboBox(PrefixImageComboBoxEdit.Properties, null);
            var priorityEdit = EditorHelpers.CreateTaskPriorityImageComboBox(null, gridControlTasks.RepositoryItems);
            colPriority.ColumnEdit = priorityEdit;
            DepartmentImageComboBoxEdit.Properties.Items.AddEnum<EmployeeDepartment>();
            StateImageComboBoxEdit.Properties.Items.AddEnum<StateEnum>();
            this.bindingSource.Add(EmployeeDataHelper.CreateDefaultEmployee());
        }
        protected override bool? UseRoundedPanel {
            get { return false; }
        }
    }
}
