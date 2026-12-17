#if NET
using DevExpress.AIIntegration.WinForms.Chat;
using DevExpress.XtraEditors;

namespace DevExpress.AI.Demos {
    partial class WorkflowVisualizationModule {
        private System.ComponentModel.IContainer components = null;

        #region Component Designer generated code

        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            layoutControl3 = new DevExpress.XtraLayout.LayoutControl();
            roundedSkinPanel1 = new RoundedSkinPanel();
            panelControl1 = new PanelControl();
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            colId = new DevExpress.XtraGrid.Columns.GridColumn();
            colItem = new DevExpress.XtraGrid.Columns.GridColumn();
            colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            colTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            colRequestedBy = new DevExpress.XtraGrid.Columns.GridColumn();
            colDate = new DevExpress.XtraGrid.Columns.GridColumn();
            colStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            colWorkflow = new DevExpress.XtraGrid.Columns.GridColumn();
            roundedSkinPanel2 = new RoundedSkinPanel();
            chatPanel = new PanelControl();
            aiChatControl = new AIChatControl();
            layoutControlGroup5 = new DevExpress.XtraLayout.LayoutControlGroup();
            lciRoundedSkinPanel1 = new DevExpress.XtraLayout.LayoutControlItem();
            replyTimer = new System.Windows.Forms.Timer(components);
            toolTipController = new DevExpress.Utils.ToolTipController(components);
            ((System.ComponentModel.ISupportInitialize)layoutControl3).BeginInit();
            layoutControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)roundedSkinPanel1).BeginInit();
            roundedSkinPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)panelControl1).BeginInit();
            panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)roundedSkinPanel2).BeginInit();
            roundedSkinPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chatPanel).BeginInit();
            chatPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)aiChatControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciRoundedSkinPanel1).BeginInit();
            SuspendLayout();
            // 
            // layoutControl3
            // 
            layoutControl3.AllowCustomization = false;
            layoutControl3.Controls.Add(roundedSkinPanel1);
            layoutControl3.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl3.Location = new System.Drawing.Point(0, 0);
            layoutControl3.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            layoutControl3.Name = "layoutControl3";
            layoutControl3.Root = layoutControlGroup5;
            layoutControl3.Size = new System.Drawing.Size(1180, 700);
            layoutControl3.TabIndex = 4;
            layoutControl3.Text = "layoutControl3";
            // 
            // roundedSkinPanel1
            // 
            roundedSkinPanel1.Controls.Add(panelControl1);
            roundedSkinPanel1.Controls.Add(roundedSkinPanel2);
            roundedSkinPanel1.Location = new System.Drawing.Point(0, 0);
            roundedSkinPanel1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            roundedSkinPanel1.Name = "roundedSkinPanel1";
            roundedSkinPanel1.Size = new System.Drawing.Size(1180, 700);
            roundedSkinPanel1.TabIndex = 3;
            // 
            // panelControl1
            // 
            panelControl1.BorderStyle = XtraEditors.Controls.BorderStyles.NoBorder;
            panelControl1.Controls.Add(gridControl);
            panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            panelControl1.Location = new System.Drawing.Point(9, 8);
            panelControl1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            panelControl1.MinimumSize = new System.Drawing.Size(21, 20);
            panelControl1.Name = "panelControl1";
            panelControl1.Size = new System.Drawing.Size(735, 616);
            panelControl1.TabIndex = 2;
            // 
            // gridControl
            // 
            gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            gridControl.Location = new System.Drawing.Point(8, 8);
            gridControl.MainView = gridView;
            gridControl.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            gridControl.Name = "gridControl";
            gridControl.Size = new System.Drawing.Size(714, 600);
            gridControl.TabIndex = 0;
            gridControl.ToolTipController = toolTipController;
            gridControl.ViewCollection.AddRange(new XtraGrid.Views.Base.BaseView[] { gridView });
            gridControl.MouseMove += OnGridMouseMove;
            gridControl.MouseUp += OnGridMouseUp;
            // 
            // gridView
            // 
            gridView.Columns.AddRange(new XtraGrid.Columns.GridColumn[] { colId, colItem, colQuantity, colTotal, colRequestedBy, colDate, colStatus, colWorkflow });
            gridView.BorderStyle = XtraEditors.Controls.BorderStyles.NoBorder;
            gridView.FocusRectStyle = XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridView.GridControl = gridControl;
            gridView.Name = "gridView";
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsCustomization.AllowGroup = false;
            gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridView.OptionsSelection.EnableAppearanceHideSelection = false;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.ShowIndicator = false;
            gridView.CustomDrawCell += OnCustomDrawCell;
            gridView.RowStyle += OnRowStyle;
            gridView.CustomUnboundColumnData += OnCustomUnboundColumnData;
            // 
            // colId
            // 
            colId.Caption = "Request ID";
            colId.FieldName = "Id";
            colId.MinWidth = 20;
            colId.Name = "colId";
            colId.Visible = true;
            colId.VisibleIndex = 0;
            colId.Width = 80;
            // 
            // colItem
            // 
            colItem.Caption = "Item";
            colItem.FieldName = "Item";
            colItem.MinWidth = 20;
            colItem.Name = "colItem";
            colItem.Visible = true;
            colItem.VisibleIndex = 1;
            colItem.Width = 160;
            // 
            // colQuantity
            // 
            colQuantity.Caption = "Qty";
            colQuantity.FieldName = "Quantity";
            colQuantity.MinWidth = 20;
            colQuantity.Name = "colQuantity";
            colQuantity.Visible = true;
            colQuantity.VisibleIndex = 2;
            colQuantity.Width = 44;
            // 
            // colTotal
            // 
            colTotal.Caption = "Total ($)";
            colTotal.DisplayFormat.FormatString = "$#,##0";
            colTotal.DisplayFormat.FormatType = Utils.FormatType.Numeric;
            colTotal.FieldName = "Total";
            colTotal.MinWidth = 20;
            colTotal.Name = "colTotal";
            colTotal.Visible = true;
            colTotal.VisibleIndex = 3;
            colTotal.Width = 80;
            // 
            // colRequestedBy
            // 
            colRequestedBy.Caption = "Requested By";
            colRequestedBy.FieldName = "RequestedBy";
            colRequestedBy.MinWidth = 20;
            colRequestedBy.Name = "colRequestedBy";
            colRequestedBy.Width = 100;
            // 
            // colDate
            // 
            colDate.Caption = "Date";
            colDate.DisplayFormat.FormatString = "MM/dd/yyyy";
            colDate.DisplayFormat.FormatType = Utils.FormatType.DateTime;
            colDate.FieldName = "Date";
            colDate.MinWidth = 20;
            colDate.Name = "colDate";
            colDate.Width = 80;
            // 
            // colStatus
            // 
            colStatus.AppearanceHeader.Options.UseTextOptions = true;
            colStatus.AppearanceHeader.TextOptions.HAlignment = Utils.HorzAlignment.Center;
            colStatus.Caption = "Order Status";
            colStatus.FieldName = "Status";
            colStatus.MinWidth = 20;
            colStatus.Name = "colStatus";
            colStatus.OptionsColumn.FixedWidth = true;
            colStatus.Visible = true;
            colStatus.VisibleIndex = 4;
            colStatus.Width = 90;
            // 
            // colWorkflow
            // 
            colWorkflow.Caption = "Workflow Status";
            colWorkflow.FieldName = "Workflow";
            colWorkflow.MinWidth = 20;
            colWorkflow.Name = "colWorkflow";
            colWorkflow.OptionsColumn.AllowSort = Utils.DefaultBoolean.False;
            colWorkflow.UnboundDataType = typeof(string);
            colWorkflow.Visible = true;
            colWorkflow.VisibleIndex = 5;
            colWorkflow.Width = 220;
            // 
            // roundedSkinPanel2
            // 
            roundedSkinPanel2.AllowResize = Utils.DefaultBoolean.True;
            roundedSkinPanel2.Controls.Add(chatPanel);
            roundedSkinPanel2.Dock = System.Windows.Forms.DockStyle.Right;
            roundedSkinPanel2.Location = new System.Drawing.Point(752, 8);
            roundedSkinPanel2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            roundedSkinPanel2.MaximumSize = new System.Drawing.Size(720, 0);
            roundedSkinPanel2.MinimumSize = new System.Drawing.Size(360, 0);
            roundedSkinPanel2.Name = "roundedSkinPanel2";
            roundedSkinPanel2.Size = new System.Drawing.Size(420, 616);
            roundedSkinPanel2.TabIndex = 5;
            // 
            // chatPanel
            // 
            chatPanel.BorderStyle = XtraEditors.Controls.BorderStyles.NoBorder;
            chatPanel.Controls.Add(aiChatControl);
            chatPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            chatPanel.Location = new System.Drawing.Point(9, 8);
            chatPanel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            chatPanel.Name = "chatPanel";
            chatPanel.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            chatPanel.Size = new System.Drawing.Size(411, 616);
            chatPanel.TabIndex = 0;
            // 
            // aiChatControl
            // 
            aiChatControl.Appearance.BackColor = System.Drawing.Color.FromArgb(244, 244, 244);
            aiChatControl.Appearance.Options.UseBackColor = true;
            aiChatControl.Dock = System.Windows.Forms.DockStyle.Fill;
            aiChatControl.Location = new System.Drawing.Point(8, 8);
            aiChatControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            aiChatControl.MinimumSize = new System.Drawing.Size(52, 57);
            aiChatControl.Name = "aiChatControl";
            aiChatControl.Size = new System.Drawing.Size(395, 600);
            aiChatControl.TabIndex = 0;
            aiChatControl.UseStreaming = Utils.DefaultBoolean.True;
            // 
            // layoutControlGroup5
            // 
            layoutControlGroup5.EnableIndentsWithoutBorders = Utils.DefaultBoolean.False;
            layoutControlGroup5.GroupBordersVisible = false;
            layoutControlGroup5.Items.AddRange(new XtraLayout.BaseLayoutItem[] { lciRoundedSkinPanel1 });
            layoutControlGroup5.Name = "Root";
            layoutControlGroup5.Size = new System.Drawing.Size(1180, 700);
            layoutControlGroup5.TextVisible = false;
            // 
            // lciRoundedSkinPanel1
            // 
            lciRoundedSkinPanel1.Control = roundedSkinPanel1;
            lciRoundedSkinPanel1.Location = new System.Drawing.Point(0, 0);
            lciRoundedSkinPanel1.Name = "lciRoundedSkinPanel1";
            lciRoundedSkinPanel1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            lciRoundedSkinPanel1.Size = new System.Drawing.Size(1180, 700);
            lciRoundedSkinPanel1.TextVisible = false;
            // 
            // replyTimer
            // 
            replyTimer.Interval = 1000;
            replyTimer.Tick += OnReplyTimerTick;
            // 
            // toolTipController
            // 
            toolTipController.GetActiveObjectInfo += OnGetToolTipInfo;
            // 
            // WorkflowVisualizationModule
            // 
            Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F);
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(layoutControl3);
            Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            Name = "WorkflowVisualizationModule";
            Size = new System.Drawing.Size(1180, 700);
            ((System.ComponentModel.ISupportInitialize)layoutControl3).EndInit();
            layoutControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)roundedSkinPanel1).EndInit();
            roundedSkinPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)panelControl1).EndInit();
            panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)roundedSkinPanel2).EndInit();
            roundedSkinPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chatPanel).EndInit();
            chatPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)aiChatControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup5).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciRoundedSkinPanel1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl3;
        private RoundedSkinPanel roundedSkinPanel1;
        private PanelControl panelControl1;
        private RoundedSkinPanel roundedSkinPanel2;
        private PanelControl chatPanel;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn colId;
        private DevExpress.XtraGrid.Columns.GridColumn colItem;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn colTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colRequestedBy;
        private DevExpress.XtraGrid.Columns.GridColumn colDate;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colWorkflow;
        private AIChatControl aiChatControl;
        private System.Windows.Forms.Timer replyTimer;
        private DevExpress.Utils.ToolTipController toolTipController;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup5;
        private DevExpress.XtraLayout.LayoutControlItem lciRoundedSkinPanel1;
    }
}
#endif
