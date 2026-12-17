Imports System.Windows.Forms

Namespace DevExpress.AI.Demos

    Partial Class ReportDesignerAIModule

        ''' <summary>
        ''' Required designer variable.
        ''' </summary>
        Private components As System.ComponentModel.IContainer = Nothing

        ''' <summary>
        ''' Clean up any resources being used.
        ''' </summary>
        ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing AndAlso (Me.components IsNot Nothing) Then
                Me.components.Dispose()
            End If

            MyBase.Dispose(disposing)
        End Sub

#Region "Component Designer generated code"
        ''' <summary>
        ''' Required method for Designer support - do not modify
        ''' the contents of this method with the code editor.
        ''' </summary>
        Private Sub InitializeComponent()
            Me.layoutControl1 = New DevExpress.XtraLayout.LayoutControl()
            Me.roundedSkinPanel1 = New DevExpress.XtraEditors.RoundedSkinPanel()
            Me.contentPanel = New System.Windows.Forms.Panel()
            Me.buttonPanel = New System.Windows.Forms.Panel()
            Me.galleryContainerPanel = New System.Windows.Forms.Panel()
            Me.btnRunDesigner = New DevExpress.XtraEditors.SimpleButton()
            Me.gallery = New DevExpress.DXperience.Demos.FeatureGalleryControl()
            Me.lblTitle = New DevExpress.XtraEditors.LabelControl()
            Me.Root = New DevExpress.XtraLayout.LayoutControlGroup()
            Me.layoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
            CType(Me.layoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.layoutControl1.SuspendLayout()
            CType(Me.roundedSkinPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.roundedSkinPanel1.SuspendLayout()
            Me.contentPanel.SuspendLayout()
            Me.buttonPanel.SuspendLayout()
            Me.galleryContainerPanel.SuspendLayout()
            CType(Me.Root, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.layoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            ' layoutControl1
            '
            Me.layoutControl1.AllowCustomization = False
            Me.layoutControl1.Controls.Add(Me.roundedSkinPanel1)
            Me.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.layoutControl1.Location = New System.Drawing.Point(0, 0)
            Me.layoutControl1.Name = "layoutControl1"
            Me.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(2862, 52, 835, 582)
            Me.layoutControl1.Root = Me.Root
            Me.layoutControl1.Size = New System.Drawing.Size(784, 432)
            Me.layoutControl1.TabIndex = 0
            Me.layoutControl1.Text = "layoutControl1"
            '
            ' roundedSkinPanel1
            '
            Me.roundedSkinPanel1.Controls.Add(Me.contentPanel)
            Me.roundedSkinPanel1.Location = New System.Drawing.Point(0, 63)
            Me.roundedSkinPanel1.Name = "roundedSkinPanel1"
            Me.roundedSkinPanel1.Size = New System.Drawing.Size(784, 369)
            Me.roundedSkinPanel1.TabIndex = 1
            Me.roundedSkinPanel1.Text = "roundedSkinPanel1"
            '
            ' contentPanel
            '
            Me.contentPanel.Controls.Add(Me.buttonPanel)
            Me.contentPanel.Controls.Add(Me.galleryContainerPanel)
            Me.contentPanel.Controls.Add(Me.lblTitle)
            Me.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.contentPanel.Location = New System.Drawing.Point(0, 0)
            Me.contentPanel.Margin = New System.Windows.Forms.Padding(0)
            Me.contentPanel.MinimumSize = New System.Drawing.Size(64, 64)
            Me.contentPanel.Name = "contentPanel"
            Me.contentPanel.Padding = New System.Windows.Forms.Padding(64)
            Me.contentPanel.Size = New System.Drawing.Size(784, 369)
            Me.contentPanel.TabIndex = 1
            '
            ' buttonPanel
            '
            Me.buttonPanel.AutoSize = True
            Me.buttonPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.buttonPanel.Controls.Add(Me.btnRunDesigner)
            Me.buttonPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.buttonPanel.Location = New System.Drawing.Point(32, 112)
            Me.buttonPanel.Margin = New System.Windows.Forms.Padding(0)
            Me.buttonPanel.Name = "buttonPanel"
            Me.buttonPanel.Size = New System.Drawing.Size(720, 22)
            Me.buttonPanel.TabIndex = 4
            '
            ' galleryContainerPanel
            '
            Me.galleryContainerPanel.AutoScroll = True
            Me.galleryContainerPanel.Controls.Add(Me.gallery)
            Me.galleryContainerPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.galleryContainerPanel.Location = New System.Drawing.Point(64, 80)
            Me.galleryContainerPanel.Margin = New System.Windows.Forms.Padding(0)
            Me.galleryContainerPanel.Name = "galleryContainerPanel"
            Me.galleryContainerPanel.Size = New System.Drawing.Size(656, 0)
            Me.galleryContainerPanel.TabIndex = 3
            '
            ' btnRunDesigner
            '
            Me.btnRunDesigner.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary
            Me.btnRunDesigner.Appearance.Options.UseBackColor = True
            Me.btnRunDesigner.AutoSize = True
            Me.btnRunDesigner.Location = New System.Drawing.Point(0, 0)
            Me.btnRunDesigner.Margin = New System.Windows.Forms.Padding(0)
            Me.btnRunDesigner.Name = "btnRunDesigner"
            Me.btnRunDesigner.Size = New System.Drawing.Size(71, 22)
            Me.btnRunDesigner.TabIndex = 2
            Me.btnRunDesigner.Text = "Run Designer"
            AddHandler Me.btnRunDesigner.Click, AddressOf Me.runDesignerBtn_Click
            '
            ' gallery
            '
            Me.gallery.AutoSize = False
            Me.gallery.Dock = System.Windows.Forms.DockStyle.Top
            Me.gallery.Location = New System.Drawing.Point(32, 48)
            Me.gallery.Margin = New System.Windows.Forms.Padding(0)
            Me.gallery.Name = "gallery"
            Me.gallery.Padding = New System.Windows.Forms.Padding(0)
            Me.gallery.Size = New System.Drawing.Size(720, 64)
            Me.gallery.TabIndex = 0
            '
            ' lblTitle
            '
            Me.lblTitle.Appearance.Font = New System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold)
            Me.lblTitle.Appearance.Options.UseFont = True
            Me.lblTitle.Appearance.Options.UseTextOptions = True
            Me.lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
            Me.lblTitle.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
            Me.lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
            Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblTitle.Location = New System.Drawing.Point(32, 32)
            Me.lblTitle.Margin = New System.Windows.Forms.Padding(0)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(188, 16)
            Me.lblTitle.TabIndex = 1
            Me.lblTitle.Text = "AI-powered Report Designer"
            '
            ' Root
            '
            Me.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[False]
            Me.Root.GroupBordersVisible = False
            Me.Root.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.layoutControlItem1})
            Me.Root.Name = "Root"
            Me.Root.Size = New System.Drawing.Size(784, 432)
            Me.Root.TextVisible = False
            '
            ' layoutControlItem1
            '
            Me.layoutControlItem1.Control = Me.roundedSkinPanel1
            Me.layoutControlItem1.Location = New System.Drawing.Point(0, 0)
            Me.layoutControlItem1.Name = "layoutControlItem1"
            Me.layoutControlItem1.Padding = New DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0)
            Me.layoutControlItem1.Size = New System.Drawing.Size(784, 432)
            Me.layoutControlItem1.TextVisible = False
            '
            ' ReportDesignerAIModule
            '
            Me.Appearance.Options.UseFont = True
            Me.Controls.Add(Me.layoutControl1)
            CType(Me.layoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.layoutControl1.ResumeLayout(False)
            CType(Me.roundedSkinPanel1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.roundedSkinPanel1.ResumeLayout(False)
            Me.contentPanel.ResumeLayout(False)
            Me.contentPanel.PerformLayout()
            Me.buttonPanel.ResumeLayout(False)
            Me.buttonPanel.PerformLayout()
            Me.galleryContainerPanel.ResumeLayout(False)
            Me.galleryContainerPanel.PerformLayout()
            CType(Me.Root, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.layoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

#End Region
        Private layoutControl1 As DevExpress.XtraLayout.LayoutControl

        Private Root As DevExpress.XtraLayout.LayoutControlGroup

        Private roundedSkinPanel1 As DevExpress.XtraEditors.RoundedSkinPanel

        Private layoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem

        Private gallery As DevExpress.DXperience.Demos.FeatureGalleryControl

        Private lblTitle As DevExpress.XtraEditors.LabelControl

        Private btnRunDesigner As DevExpress.XtraEditors.SimpleButton

        Private contentPanel As System.Windows.Forms.Panel

        Private buttonPanel As System.Windows.Forms.Panel

        Private galleryContainerPanel As System.Windows.Forms.Panel
    End Class
End Namespace
