#if NET
using DevExpress.AIIntegration.WinForms.Chat;
using DevExpress.XtraEditors;

namespace DevExpress.AI.Demos {
    partial class AgentModuleBase {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if(disposing) {
                if(Options != null)
                    Options.PropertyChanged -= OptionsPropertyChanged;
                if(optionsBindingSource != null)
                    optionsBindingSource.Dispose();
                if(components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent() {
            aiChatControl = new AIChatControl();
            layoutControl3 = new DevExpress.XtraLayout.LayoutControl();
            roundedSkinPanel1 = new RoundedSkinPanel();
            optionsContainerPanel = new SidePanel();
            panelControl1 = new PanelControl();
            noteLabelControl = new LabelControl();
            optionsSidePanel = new SidePanel();
            optionsTabPane = new DevExpress.XtraBars.Navigation.TabPane();
            optionsPage = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            optionsDataLayoutControl = new DevExpress.XtraDataLayout.DataLayoutControl();
            optionsRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlGroup5 = new DevExpress.XtraLayout.LayoutControlGroup();
            lciRoundedSkinPanel1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)aiChatControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControl3).BeginInit();
            layoutControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)roundedSkinPanel1).BeginInit();
            roundedSkinPanel1.SuspendLayout();
            optionsContainerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)panelControl1).BeginInit();
            panelControl1.SuspendLayout();
            optionsSidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)optionsTabPane).BeginInit();
            optionsTabPane.SuspendLayout();
            optionsPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)optionsDataLayoutControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)optionsRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciRoundedSkinPanel1).BeginInit();
            SuspendLayout();
            // 
            // aiChatControl
            // 
            aiChatControl.Appearance.BackColor = System.Drawing.Color.FromArgb(244, 244, 244);
            aiChatControl.Appearance.Options.UseBackColor = true;
            aiChatControl.Dock = System.Windows.Forms.DockStyle.Fill;
            aiChatControl.Location = new System.Drawing.Point(8, 8);
            aiChatControl.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            aiChatControl.MinimumSize = new System.Drawing.Size(35, 35);
            aiChatControl.Name = "aiChatControl";
            aiChatControl.Size = new System.Drawing.Size(958, 417);
            aiChatControl.TabIndex = 0;
            aiChatControl.UseStreaming = Utils.DefaultBoolean.True;
            // 
            // layoutControl3
            // 
            layoutControl3.AllowCustomization = false;
            layoutControl3.Controls.Add(roundedSkinPanel1);
            layoutControl3.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl3.Location = new System.Drawing.Point(0, 0);
            layoutControl3.Name = "layoutControl3";
            layoutControl3.Root = layoutControlGroup5;
            layoutControl3.Size = new System.Drawing.Size(992, 521);
            layoutControl3.TabIndex = 4;
            layoutControl3.Text = "layoutControl3";
            // 
            // roundedSkinPanel1
            // 
            roundedSkinPanel1.Controls.Add(optionsContainerPanel);
            roundedSkinPanel1.Location = new System.Drawing.Point(0, 70);
            roundedSkinPanel1.Name = "roundedSkinPanel1";
            roundedSkinPanel1.Size = new System.Drawing.Size(992, 451);
            roundedSkinPanel1.TabIndex = 3;
            //
            // optionsContainerPanel
            //
            optionsContainerPanel.Controls.Add(panelControl1);
            optionsContainerPanel.Controls.Add(optionsSidePanel);
            optionsContainerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            optionsContainerPanel.Location = new System.Drawing.Point(9, 9);
            optionsContainerPanel.Margin = new System.Windows.Forms.Padding(2);
            optionsContainerPanel.MinimumSize = new System.Drawing.Size(32, 32);
            optionsContainerPanel.Name = "optionsContainerPanel";
            optionsContainerPanel.Size = new System.Drawing.Size(974, 433);
            optionsContainerPanel.TabIndex = 1;
            optionsContainerPanel.Text = "optionsContainerPanel";
            // 
            // panelControl1
            // 
            panelControl1.BorderStyle = XtraEditors.Controls.BorderStyles.NoBorder;
            panelControl1.Controls.Add(aiChatControl);
            panelControl1.Controls.Add(noteLabelControl);
            panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            panelControl1.Location = new System.Drawing.Point(0, 0);
            panelControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            panelControl1.Name = "panelControl1";
            panelControl1.Padding = new System.Windows.Forms.Padding(4);
            panelControl1.Size = new System.Drawing.Size(974, 433);
            panelControl1.TabIndex = 2;
            //
            // noteLabelControl
            //
            noteLabelControl.Appearance.Options.UseTextOptions = true;
            noteLabelControl.Appearance.TextOptions.HAlignment = Utils.HorzAlignment.Center;
            noteLabelControl.Appearance.TextOptions.WordWrap = Utils.WordWrap.Wrap;
            noteLabelControl.AutoSizeMode = LabelAutoSizeMode.Vertical;
            noteLabelControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            noteLabelControl.Location = new System.Drawing.Point(8, 412);
            noteLabelControl.Name = "noteLabelControl";
            noteLabelControl.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            noteLabelControl.Size = new System.Drawing.Size(958, 17);
            noteLabelControl.TabIndex = 1;
            noteLabelControl.Visible = false;
            //
            // optionsSidePanel
            //
            optionsSidePanel.Controls.Add(optionsTabPane);
            optionsSidePanel.Dock = System.Windows.Forms.DockStyle.Right;
            optionsSidePanel.Location = new System.Drawing.Point(724, 0);
            optionsSidePanel.Margin = new System.Windows.Forms.Padding(2);
            optionsSidePanel.Name = "optionsSidePanel";
            optionsSidePanel.Size = new System.Drawing.Size(250, 433);
            optionsSidePanel.TabIndex = 3;
            optionsSidePanel.Text = "optionsSidePanel";
            optionsSidePanel.Visible = false;
            //
            // optionsTabPane
            //
            optionsTabPane.Controls.Add(optionsPage);
            optionsTabPane.Dock = System.Windows.Forms.DockStyle.Fill;
            optionsTabPane.Location = new System.Drawing.Point(1, 0);
            optionsTabPane.Margin = new System.Windows.Forms.Padding(2);
            optionsTabPane.Name = "optionsTabPane";
            optionsTabPane.Pages.AddRange(new XtraBars.Navigation.NavigationPageBase[] { optionsPage });
            optionsTabPane.RegularSize = new System.Drawing.Size(249, 433);
            optionsTabPane.SelectedPage = optionsPage;
            optionsTabPane.Size = new System.Drawing.Size(249, 433);
            optionsTabPane.TabIndex = 0;
            optionsTabPane.Text = "optionsTabPane";
            //
            // optionsPage
            //
            optionsPage.Caption = "Options";
            optionsPage.Controls.Add(optionsDataLayoutControl);
            optionsPage.Margin = new System.Windows.Forms.Padding(2);
            optionsPage.Name = "optionsPage";
            optionsPage.Size = new System.Drawing.Size(249, 400);
            //
            // optionsDataLayoutControl
            //
            optionsDataLayoutControl.AllowCustomization = false;
            optionsDataLayoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            optionsDataLayoutControl.Location = new System.Drawing.Point(0, 0);
            optionsDataLayoutControl.Name = "optionsDataLayoutControl";
            optionsDataLayoutControl.Root = optionsRoot;
            optionsDataLayoutControl.Size = new System.Drawing.Size(249, 400);
            optionsDataLayoutControl.TabIndex = 0;
            optionsDataLayoutControl.Text = "optionsDataLayoutControl";
            //
            // optionsRoot
            //
            optionsRoot.EnableIndentsWithoutBorders = Utils.DefaultBoolean.True;
            optionsRoot.GroupBordersVisible = false;
            optionsRoot.Name = "optionsRoot";
            optionsRoot.Size = new System.Drawing.Size(249, 400);
            optionsRoot.TextVisible = false;
            //
            // layoutControlGroup5
            // 
            layoutControlGroup5.EnableIndentsWithoutBorders = Utils.DefaultBoolean.False;
            layoutControlGroup5.GroupBordersVisible = false;
            layoutControlGroup5.Items.AddRange(new XtraLayout.BaseLayoutItem[] { lciRoundedSkinPanel1 });
            layoutControlGroup5.Name = "Root";
            layoutControlGroup5.Size = new System.Drawing.Size(992, 521);
            layoutControlGroup5.TextVisible = false;
            // 
            // lciRoundedSkinPanel1
            // 
            lciRoundedSkinPanel1.Control = roundedSkinPanel1;
            lciRoundedSkinPanel1.Location = new System.Drawing.Point(0, 0);
            lciRoundedSkinPanel1.Name = "lciRoundedSkinPanel1";
            lciRoundedSkinPanel1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            lciRoundedSkinPanel1.Size = new System.Drawing.Size(992, 521);
            lciRoundedSkinPanel1.TextVisible = false;
            // 
            // AgentModuleBase
            // 
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(layoutControl3);
            Name = "AgentModuleBase";
            Size = new System.Drawing.Size(992, 521);
            ((System.ComponentModel.ISupportInitialize)aiChatControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControl3).EndInit();
            layoutControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)roundedSkinPanel1).EndInit();
            roundedSkinPanel1.ResumeLayout(false);
            optionsContainerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)panelControl1).EndInit();
            panelControl1.ResumeLayout(false);
            panelControl1.PerformLayout();
            optionsSidePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)optionsTabPane).EndInit();
            optionsTabPane.ResumeLayout(false);
            optionsPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)optionsDataLayoutControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)optionsRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup5).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciRoundedSkinPanel1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private XtraLayout.LayoutControl layoutControl3;
        private XtraLayout.LayoutControlGroup layoutControlGroup5;
        private AIChatControl aiChatControl;
        private RoundedSkinPanel roundedSkinPanel1;
        private XtraLayout.LayoutControlItem lciRoundedSkinPanel1;
        private SidePanel optionsContainerPanel;
        private PanelControl panelControl1;
        private LabelControl noteLabelControl;
        private SidePanel optionsSidePanel;
        private XtraBars.Navigation.TabPane optionsTabPane;
        private XtraBars.Navigation.TabNavigationPage optionsPage;
        private XtraDataLayout.DataLayoutControl optionsDataLayoutControl;
        private XtraLayout.LayoutControlGroup optionsRoot;
    }
}
#endif
