using System.Windows.Forms;

namespace DevExpress.AI.Demos {
    partial class ReportDesignerAIModule {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            roundedSkinPanel1 = new DevExpress.XtraEditors.RoundedSkinPanel();
            contentPanel = new System.Windows.Forms.Panel();
            buttonPanel = new System.Windows.Forms.Panel();
            galleryContainerPanel = new System.Windows.Forms.Panel();
            btnRunDesigner = new DevExpress.XtraEditors.SimpleButton();
            gallery = new DevExpress.DXperience.Demos.FeatureGalleryControl();
            lblTitle = new DevExpress.XtraEditors.LabelControl();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)roundedSkinPanel1).BeginInit();
            roundedSkinPanel1.SuspendLayout();
            contentPanel.SuspendLayout();
            buttonPanel.SuspendLayout();
            galleryContainerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            SuspendLayout();
            //
            // layoutControl1
            //
            layoutControl1.AllowCustomization = false;
            layoutControl1.Controls.Add(roundedSkinPanel1);
            layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl1.Location = new System.Drawing.Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2862, 52, 835, 582);
            layoutControl1.Root = Root;
            layoutControl1.Size = new System.Drawing.Size(784, 432);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            //
            // roundedSkinPanel1
            //
            roundedSkinPanel1.Controls.Add(contentPanel);
            roundedSkinPanel1.Location = new System.Drawing.Point(0, 63);
            roundedSkinPanel1.Name = "roundedSkinPanel1";
            roundedSkinPanel1.Size = new System.Drawing.Size(784, 369);
            roundedSkinPanel1.TabIndex = 1;
            roundedSkinPanel1.Text = "roundedSkinPanel1";
            //
            // contentPanel
            //
            contentPanel.Controls.Add(buttonPanel);
            contentPanel.Controls.Add(galleryContainerPanel);
            contentPanel.Controls.Add(lblTitle);
            contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            contentPanel.Location = new System.Drawing.Point(0, 0);
            contentPanel.Margin = new System.Windows.Forms.Padding(0);
            contentPanel.MinimumSize = new System.Drawing.Size(64, 64);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new System.Windows.Forms.Padding(64);
            contentPanel.Size = new System.Drawing.Size(784, 369);
            contentPanel.TabIndex = 1;
            //
            // buttonPanel
            //
            buttonPanel.AutoSize = true;
            buttonPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            buttonPanel.Controls.Add(btnRunDesigner);
            buttonPanel.Dock = System.Windows.Forms.DockStyle.Top;
            buttonPanel.Location = new System.Drawing.Point(32, 112);
            buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new System.Drawing.Size(720, 22);
            buttonPanel.TabIndex = 4;
            //
            // galleryContainerPanel
            //
            galleryContainerPanel.AutoScroll = true;
            galleryContainerPanel.Controls.Add(gallery);
            galleryContainerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            galleryContainerPanel.Location = new System.Drawing.Point(64, 80);
            galleryContainerPanel.Margin = new System.Windows.Forms.Padding(0);
            galleryContainerPanel.Name = "galleryContainerPanel";
            galleryContainerPanel.Size = new System.Drawing.Size(656, 0);
            galleryContainerPanel.TabIndex = 3;
            //
            // btnRunDesigner
            //
            btnRunDesigner.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary;
            btnRunDesigner.Appearance.Options.UseBackColor = true;
            btnRunDesigner.AutoSize = true;
            btnRunDesigner.Location = new System.Drawing.Point(0, 0);
            btnRunDesigner.Margin = new System.Windows.Forms.Padding(0);
            btnRunDesigner.Name = "btnRunDesigner";
            btnRunDesigner.Size = new System.Drawing.Size(71, 22);
            btnRunDesigner.TabIndex = 2;
            btnRunDesigner.Text = "Run Designer";
            btnRunDesigner.Click += runDesignerBtn_Click;
            //
            // gallery
            //
            gallery.AutoSize = false;
            gallery.Dock = System.Windows.Forms.DockStyle.Top;
            gallery.Location = new System.Drawing.Point(32, 48);
            gallery.Margin = new System.Windows.Forms.Padding(0);
            gallery.Name = "gallery";
            gallery.Padding = new System.Windows.Forms.Padding(0);
            gallery.Size = new System.Drawing.Size(720, 64);
            gallery.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Appearance.Options.UseTextOptions = true;
            lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            lblTitle.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal;
            lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitle.Location = new System.Drawing.Point(32, 32);
            lblTitle.Margin = new System.Windows.Forms.Padding(0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(188, 16);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "AI-powered Report Designer";
            //
            // Root
            //
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.False;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1 });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(784, 432);
            Root.TextVisible = false;
            //
            // layoutControlItem1
            //
            layoutControlItem1.Control = roundedSkinPanel1;
            layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            layoutControlItem1.Size = new System.Drawing.Size(784, 432);
            layoutControlItem1.TextVisible = false;
            //
            // ReportDesignerAIModule
            //
            Appearance.Options.UseFont = true;
            Controls.Add(layoutControl1);
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)roundedSkinPanel1).EndInit();
            roundedSkinPanel1.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            galleryContainerPanel.ResumeLayout(false);
            galleryContainerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private XtraLayout.LayoutControl layoutControl1;
        private XtraLayout.LayoutControlGroup Root;
        private XtraEditors.RoundedSkinPanel roundedSkinPanel1;
        private XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.DXperience.Demos.FeatureGalleryControl gallery;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.SimpleButton btnRunDesigner;
        private Panel contentPanel;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Panel galleryContainerPanel;
    }
}
