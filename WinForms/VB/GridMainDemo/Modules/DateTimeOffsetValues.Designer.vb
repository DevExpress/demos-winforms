Namespace DevExpress.XtraGrid.Demos

    Partial Class DateTimeOffsetValues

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
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DevExpress.XtraGrid.Demos.DateTimeOffsetValues))
            Me.sidePanel1 = New DevExpress.XtraEditors.SidePanel()
            Me.navigationPane1 = New DevExpress.XtraBars.Navigation.TabPane()
            Me.navigationPage1 = New DevExpress.XtraBars.Navigation.TabNavigationPage()
            Me.layoutControl2 = New DevExpress.XtraLayout.LayoutControl()
            Me.airportsEdit = New DevExpress.XtraEditors.LookUpEdit()
            Me.layoutControlGroup1 = New DevExpress.XtraLayout.LayoutControlGroup()
            Me.emptySpaceItem1 = New DevExpress.XtraLayout.EmptySpaceItem()
            Me.layoutControlGroup2 = New DevExpress.XtraLayout.LayoutControlGroup()
            Me.layoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
            Me.htmlTemplateCollection1 = New DevExpress.Utils.Html.HtmlTemplateCollection()
            Me.htmlTemplateGridCell = New DevExpress.Utils.Html.HtmlTemplate()
            Me.gridControl1 = New DevExpress.XtraGrid.GridControl()
            Me.gridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
            Me.colArrival = New DevExpress.XtraGrid.Columns.GridColumn()
            Me.repositoryItemDateEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
            Me.colArrivalDestinationTime = New DevExpress.XtraGrid.Columns.GridColumn()
            Me.repositoryItemDateTimeOffsetEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemDateTimeOffsetEdit()
            Me.colDeparture = New DevExpress.XtraGrid.Columns.GridColumn()
            Me.colDestination = New DevExpress.XtraGrid.Columns.GridColumn()
            Me.repositoryItemImageComboBox1 = New DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox()
            Me.flagImageCollection = New DevExpress.Utils.DPIAwareImageCollection(Me.components)
            Me.sidePanel1.SuspendLayout()
            CType((Me.navigationPane1), System.ComponentModel.ISupportInitialize).BeginInit()
            Me.navigationPane1.SuspendLayout()
            Me.navigationPage1.SuspendLayout()
            CType((Me.layoutControl2), System.ComponentModel.ISupportInitialize).BeginInit()
            Me.layoutControl2.SuspendLayout()
            CType((Me.airportsEdit.Properties), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.layoutControlGroup1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.emptySpaceItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.layoutControlGroup2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.layoutControlItem2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.gridControl1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.gridView1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.repositoryItemDateEdit1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.repositoryItemDateEdit1.CalendarTimeProperties), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.repositoryItemDateTimeOffsetEdit1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.repositoryItemImageComboBox1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.flagImageCollection), System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            ' 
            ' sidePanel1
            ' 
            Me.sidePanel1.Controls.Add(Me.navigationPane1)
            Me.sidePanel1.Dock = System.Windows.Forms.DockStyle.Right
            Me.sidePanel1.Location = New System.Drawing.Point(519, 0)
            Me.sidePanel1.Name = "sidePanel1"
            Me.sidePanel1.Size = New System.Drawing.Size(267, 428)
            Me.sidePanel1.TabIndex = 3
            Me.sidePanel1.Text = "sidePanel1"
            ' 
            ' navigationPane1
            ' 
            Me.navigationPane1.Controls.Add(Me.navigationPage1)
            Me.navigationPane1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.navigationPane1.Location = New System.Drawing.Point(1, 0)
            Me.navigationPane1.Name = "navigationPane1"
            Me.navigationPane1.PageProperties.AppearanceCaption.Options.UseTextOptions = True
            Me.navigationPane1.PageProperties.AppearanceCaption.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter
            Me.navigationPane1.Pages.AddRange(New DevExpress.XtraBars.Navigation.NavigationPageBase() {Me.navigationPage1})
            Me.navigationPane1.RegularSize = New System.Drawing.Size(266, 428)
            Me.navigationPane1.SelectedPage = Me.navigationPage1
            Me.navigationPane1.Size = New System.Drawing.Size(266, 428)
            Me.navigationPane1.TabIndex = 8
            Me.navigationPane1.Text = "navigationPane1"
            ' 
            ' navigationPage1
            ' 
            Me.navigationPage1.Caption = "Options"
            Me.navigationPage1.Controls.Add(Me.layoutControl2)
            Me.navigationPage1.Name = "navigationPage1"
            Me.navigationPage1.Size = New System.Drawing.Size(266, 395)
            ' 
            ' layoutControl2
            ' 
            Me.layoutControl2.AllowCustomization = False
            Me.layoutControl2.Controls.Add(Me.airportsEdit)
            Me.layoutControl2.Dock = System.Windows.Forms.DockStyle.Fill
            Me.layoutControl2.Location = New System.Drawing.Point(0, 0)
            Me.layoutControl2.Name = "layoutControl2"
            Me.layoutControl2.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(1032, 180, 450, 350)
            Me.layoutControl2.Root = Me.layoutControlGroup1
            Me.layoutControl2.Size = New System.Drawing.Size(266, 395)
            Me.layoutControl2.TabIndex = 0
            Me.layoutControl2.Text = "layoutControl2"
            ' 
            ' airportsEdit
            ' 
            Me.airportsEdit.EditValue = ""
            Me.airportsEdit.Location = New System.Drawing.Point(12, 50)
            Me.airportsEdit.Name = "airportsEdit"
            Me.airportsEdit.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
            Me.airportsEdit.Properties.NullText = ""
            Me.airportsEdit.Properties.ShowHeader = False
            Me.airportsEdit.Size = New System.Drawing.Size(242, 20)
            Me.airportsEdit.StyleController = Me.layoutControl2
            Me.airportsEdit.TabIndex = 0
            AddHandler Me.airportsEdit.EditValueChanged, New System.EventHandler(AddressOf Me.airportsEdit_EditValueChanged)
            ' 
            ' layoutControlGroup1
            ' 
            Me.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[False]
            Me.layoutControlGroup1.GroupBordersVisible = False
            Me.layoutControlGroup1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.emptySpaceItem1, Me.layoutControlGroup2})
            Me.layoutControlGroup1.Name = "Root"
            Me.layoutControlGroup1.Size = New System.Drawing.Size(266, 395)
            Me.layoutControlGroup1.TextVisible = False
            ' 
            ' emptySpaceItem1
            ' 
            Me.emptySpaceItem1.Location = New System.Drawing.Point(0, 82)
            Me.emptySpaceItem1.Name = "emptySpaceItem1"
            Me.emptySpaceItem1.Size = New System.Drawing.Size(266, 313)
            ' 
            ' layoutControlGroup2
            ' 
            Me.layoutControlGroup2.GroupStyle = DevExpress.Utils.GroupStyle.Title
            Me.layoutControlGroup2.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.layoutControlItem2})
            Me.layoutControlGroup2.Location = New System.Drawing.Point(0, 0)
            Me.layoutControlGroup2.Name = "layoutControlGroup2"
            Me.layoutControlGroup2.Size = New System.Drawing.Size(266, 82)
            Me.layoutControlGroup2.Spacing = New DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0)
            Me.layoutControlGroup2.Text = "Time Zone"
            ' 
            ' layoutControlItem2
            ' 
            Me.layoutControlItem2.Control = Me.airportsEdit
            Me.layoutControlItem2.Location = New System.Drawing.Point(0, 0)
            Me.layoutControlItem2.Name = "layoutControlItem1"
            Me.layoutControlItem2.Size = New System.Drawing.Size(246, 40)
            Me.layoutControlItem2.Text = "Show departures from the airport:"
            Me.layoutControlItem2.TextLocation = DevExpress.Utils.Locations.Top
            Me.layoutControlItem2.TextSize = New System.Drawing.Size(165, 13)
            ' 
            ' htmlTemplateCollection1
            ' 
            Me.htmlTemplateCollection1.AddRange(New DevExpress.Utils.Html.HtmlTemplate() {Me.htmlTemplateGridCell})
            ' 
            ' htmlTemplateGridCell
            ' 
            Me.htmlTemplateGridCell.Name = "htmlTemplateGridCell"
            Me.htmlTemplateGridCell.Styles = resources.GetString("htmlTemplateGridCell.Styles")
            Me.htmlTemplateGridCell.Template = resources.GetString("htmlTemplateGridCell.Template")
            ' 
            ' gridControl1
            ' 
            Me.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridControl1.Location = New System.Drawing.Point(0, 0)
            Me.gridControl1.MainView = Me.gridView1
            Me.gridControl1.Name = "gridControl1"
            Me.gridControl1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repositoryItemDateEdit1, Me.repositoryItemDateTimeOffsetEdit1, Me.repositoryItemImageComboBox1})
            Me.gridControl1.Size = New System.Drawing.Size(519, 428)
            Me.gridControl1.TabIndex = 9
            Me.gridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gridView1})
            ' 
            ' gridView1
            ' 
            Me.gridView1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            Me.gridView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colArrival, Me.colArrivalDestinationTime, Me.colDeparture, Me.colDestination})
            Me.gridView1.GridControl = Me.gridControl1
            Me.gridView1.GroupCount = 1
            Me.gridView1.Name = "gridView1"
            Me.gridView1.OptionsBehavior.Editable = False
            Me.gridView1.OptionsMenu.ShowConditionalFormatFiltersItem = True
            Me.gridView1.OptionsMenu.ShowConditionalFormattingItem = True
            Me.gridView1.OptionsView.ShowGroupedColumns = True
            Me.gridView1.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colDeparture, DevExpress.Data.ColumnSortOrder.Ascending)})
            AddHandler Me.gridView1.CustomDrawCell, New DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(AddressOf Me.gridView1_CustomDrawCell)
            ' 
            ' colArrival
            ' 
            Me.colArrival.Caption = "Arrival"
            Me.colArrival.ColumnEdit = Me.repositoryItemDateEdit1
            Me.colArrival.FieldName = "Arrival"
            Me.colArrival.GroupFormat.FormatString = "d MMM"
            Me.colArrival.GroupFormat.FormatType = DevExpress.Utils.FormatType.DateTime
            Me.colArrival.Name = "colArrival"
            Me.colArrival.Visible = True
            Me.colArrival.VisibleIndex = 2
            Me.colArrival.Width = 115
            ' 
            ' repositoryItemDateEdit1
            ' 
            Me.repositoryItemDateEdit1.AutoHeight = False
            Me.repositoryItemDateEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
            Me.repositoryItemDateEdit1.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
            Me.repositoryItemDateEdit1.DisplayFormat.FormatString = "d MMM HH:mm zzz"
            Me.repositoryItemDateEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
            Me.repositoryItemDateEdit1.MaskSettings.[Set]("MaskManagerType", GetType(DevExpress.Data.Mask.DateTimeOffsetMaskManager))
            Me.repositoryItemDateEdit1.MaskSettings.[Set]("MaskManagerSignature", "allowNull=False")
            Me.repositoryItemDateEdit1.Name = "repositoryItemDateEdit1"
            ' 
            ' colArrivalDestinationTime
            ' 
            Me.colArrivalDestinationTime.Caption = "Arrival (Destination Time)"
            Me.colArrivalDestinationTime.ColumnEdit = Me.repositoryItemDateTimeOffsetEdit1
            Me.colArrivalDestinationTime.FieldName = "Arrival"
            Me.colArrivalDestinationTime.Name = "colArrivalDestinationTime"
            Me.colArrivalDestinationTime.OptionsFilter.AllowFilter = False
            Me.colArrivalDestinationTime.Visible = True
            Me.colArrivalDestinationTime.VisibleIndex = 3
            Me.colArrivalDestinationTime.Width = 116
            ' 
            ' repositoryItemDateTimeOffsetEdit1
            ' 
            Me.repositoryItemDateTimeOffsetEdit1.AutoHeight = False
            Me.repositoryItemDateTimeOffsetEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
            Me.repositoryItemDateTimeOffsetEdit1.DisplayFormat.FormatString = "d MMM HH:mm zzz"
            Me.repositoryItemDateTimeOffsetEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
            Me.repositoryItemDateTimeOffsetEdit1.Name = "repositoryItemDateTimeOffsetEdit1"
            ' 
            ' colDeparture
            ' 
            Me.colDeparture.Caption = "Departure"
            Me.colDeparture.ColumnEdit = Me.repositoryItemDateEdit1
            Me.colDeparture.FieldName = "Departure"
            Me.colDeparture.GroupFormat.FormatString = "d MMM"
            Me.colDeparture.GroupFormat.FormatType = DevExpress.Utils.FormatType.DateTime
            Me.colDeparture.Name = "colDeparture"
            Me.colDeparture.Visible = True
            Me.colDeparture.VisibleIndex = 1
            Me.colDeparture.Width = 105
            ' 
            ' colDestination
            ' 
            Me.colDestination.Caption = "Destination"
            Me.colDestination.ColumnEdit = Me.repositoryItemImageComboBox1
            Me.colDestination.FieldName = "Destination"
            Me.colDestination.Name = "colDestination"
            Me.colDestination.Visible = True
            Me.colDestination.VisibleIndex = 0
            Me.colDestination.Width = 160
            ' 
            ' repositoryItemImageComboBox1
            ' 
            Me.repositoryItemImageComboBox1.AutoHeight = False
            Me.repositoryItemImageComboBox1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
            Me.repositoryItemImageComboBox1.Name = "repositoryItemImageComboBox1"
            Me.repositoryItemImageComboBox1.SmallImages = Me.flagImageCollection
            ' 
            ' flagImageCollection
            ' 
            Me.flagImageCollection.Images.AddRange(New DevExpress.Utils.DefaultImage() {New DevExpress.Utils.DefaultImage(New DevExpress.Utils.ProjectImageLocator(GetType(DevExpress.XtraGrid.Demos.Properties.Resources), "countryAE", "countryAE")), New DevExpress.Utils.DefaultImage(New DevExpress.Utils.ProjectImageLocator(GetType(DevExpress.XtraGrid.Demos.Properties.Resources), "countryAU", "countryAU")), New DevExpress.Utils.DefaultImage(New DevExpress.Utils.ProjectImageLocator(GetType(DevExpress.XtraGrid.Demos.Properties.Resources), "countryCA", "countryCA")), New DevExpress.Utils.DefaultImage(New DevExpress.Utils.ProjectImageLocator(GetType(DevExpress.XtraGrid.Demos.Properties.Resources), "countryDE", "countryDE")), New DevExpress.Utils.DefaultImage(New DevExpress.Utils.ProjectImageLocator(GetType(DevExpress.XtraGrid.Demos.Properties.Resources), "countryGB", "countryGB")), New DevExpress.Utils.DefaultImage(New DevExpress.Utils.ProjectImageLocator(GetType(DevExpress.XtraGrid.Demos.Properties.Resources), "countryJP", "countryJP")), New DevExpress.Utils.DefaultImage(New DevExpress.Utils.ProjectImageLocator(GetType(DevExpress.XtraGrid.Demos.Properties.Resources), "countryUS", "countryUS"))})
            Me.flagImageCollection.ImageSize = New System.Drawing.Size(16, 11)
            Me.flagImageCollection.Owner = Me
            Me.flagImageCollection.Stream = CType((resources.GetObject("flagImageCollection.Stream")), DevExpress.Utils.DPIAwareImageCollectionStreamer)
            ' 
            ' DateTimeOffsetValues
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6F, 13F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.gridControl1)
            Me.Controls.Add(Me.sidePanel1)
            Me.Name = "DateTimeOffsetValues"
            Me.Size = New System.Drawing.Size(786, 428)
            Me.sidePanel1.ResumeLayout(False)
            CType((Me.navigationPane1), System.ComponentModel.ISupportInitialize).EndInit()
            Me.navigationPane1.ResumeLayout(False)
            Me.navigationPage1.ResumeLayout(False)
            CType((Me.layoutControl2), System.ComponentModel.ISupportInitialize).EndInit()
            Me.layoutControl2.ResumeLayout(False)
            CType((Me.airportsEdit.Properties), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.layoutControlGroup1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.emptySpaceItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.layoutControlGroup2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.layoutControlItem2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.gridControl1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.gridView1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.repositoryItemDateEdit1.CalendarTimeProperties), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.repositoryItemDateEdit1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.repositoryItemDateTimeOffsetEdit1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.repositoryItemImageComboBox1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.flagImageCollection), System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

#End Region
        Private sidePanel1 As DevExpress.XtraEditors.SidePanel

        Private navigationPane1 As DevExpress.XtraBars.Navigation.TabPane

        Private navigationPage1 As DevExpress.XtraBars.Navigation.TabNavigationPage

        Private layoutControl2 As DevExpress.XtraLayout.LayoutControl

        Private layoutControlGroup1 As DevExpress.XtraLayout.LayoutControlGroup

        Private emptySpaceItem1 As DevExpress.XtraLayout.EmptySpaceItem

        Private layoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem

        Private airportsEdit As DevExpress.XtraEditors.LookUpEdit

        Private layoutControlGroup2 As DevExpress.XtraLayout.LayoutControlGroup

        Private gridControl1 As DevExpress.XtraGrid.GridControl

        Private gridView1 As DevExpress.XtraGrid.Views.Grid.GridView

        Private colArrival As DevExpress.XtraGrid.Columns.GridColumn

        Private repositoryItemDateEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemDateEdit

        Private colArrivalDestinationTime As DevExpress.XtraGrid.Columns.GridColumn

        Private repositoryItemDateTimeOffsetEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemDateTimeOffsetEdit

        Private colDeparture As DevExpress.XtraGrid.Columns.GridColumn

        Private colDestination As DevExpress.XtraGrid.Columns.GridColumn

        Private repositoryItemImageComboBox1 As DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox

        Private htmlTemplateCollection1 As DevExpress.Utils.Html.HtmlTemplateCollection

        Private htmlTemplateGridCell As DevExpress.Utils.Html.HtmlTemplate

        Private flagImageCollection As DevExpress.Utils.DPIAwareImageCollection
    End Class
End Namespace
