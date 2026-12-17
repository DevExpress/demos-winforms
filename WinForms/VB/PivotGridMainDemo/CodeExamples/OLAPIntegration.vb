Imports System.Data
Imports System.Windows.Forms
Imports DevExpress.DXperience.Demos.CodeDemo
Imports DevExpress.XtraEditors
Imports DevExpress.XtraPivotGrid
Imports DevExpress.Utils
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPivotGrid.Data
Imports System
Imports System.IO
Imports DevExpress.Data.PivotGrid
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Collections.Generic
Imports System.Linq
Imports System.ComponentModel

Namespace DevExpress.XtraPivotGrid.Demos.CodeExamples

    <DevExpress.DXperience.Demos.CodeDemo.CodeExampleClass("OLAP", "OLAPIntegration.cs")>
    Public Module OLAPIntegration

        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleSetUp>
        Public Function SetUp(ByVal sampleHost As DevExpress.XtraEditors.XtraUserControl) As Object()
            Dim pivotGridControl As DevExpress.XtraPivotGrid.PivotGridControl = New DevExpress.XtraPivotGrid.PivotGridControl()
            pivotGridControl.BeginInit()
            pivotGridControl.Dock = System.Windows.Forms.DockStyle.Fill
            pivotGridControl.OptionsBehavior.UseAsyncMode = True
            pivotGridControl.OptionsView.ShowColumnTotals = False
            pivotGridControl.OptionsCustomization.AllowFilterBySummary = False
            pivotGridControl.EndInit()
            pivotGridControl.Parent = sampleHost
            Return New Object() {pivotGridControl}
        End Function

        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleTearDown>
        Public Sub TearDown(ByVal sampleHost As DevExpress.XtraEditors.XtraUserControl)
            TryCast(sampleHost.Controls(CInt((0))), DevExpress.XtraPivotGrid.PivotGridControl).Dispose()
        End Sub

#If Not NET
        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleCase("OLAP Drill Down", New System.Type() {GetType(DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper), GetType(DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPDrillDownForm)})>
        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleUnderlineTokens("CreateDrillDownDataSource", "OLAPDrillDownForm")>
        Public Sub OLAPDrillDown(ByVal pivotGridControl As DevExpress.XtraPivotGrid.PivotGridControl)
            ' To run this example, you should have Microsoft SQL Server Analysis Services OLE DB 8.0 (or later) 
            ' installed on your system. You can get the latest version of this provider here: 
            ' http://www.microsoft.com/en-us/download/details.aspx?id=16978#ASOLEDB
            AddHandler pivotGridControl.CellDoubleClick, Async Sub(s, e)
                Try
                    pivotGridControl.LoadingPanelVisible = True
                    Dim ds As DevExpress.XtraPivotGrid.PivotDrillDownDataSource = Await e.CreateDrillDownDataSourceAsync()
                    pivotGridControl.LoadingPanelVisible = False
                    Using form As DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPDrillDownForm = New DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPDrillDownForm(ds)
                        form.ShowDialog()
                    End Using
                Catch ex As System.Exception
                    pivotGridControl.LoadingPanelVisible = False
                    Call DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message)
                End Try
            End Sub
            If Not DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper.ConnectToAdventureWorks(pivotGridControl, True) Then Return
        End Sub

#End If
        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleCase("OLAP KPI", New System.Type() {GetType(DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper)})>
        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleUnderlineTokens("KPIGraphic")>
        Public Sub OLAPKPI(ByVal pivotGridControl As DevExpress.XtraPivotGrid.PivotGridControl)
            ' To run this example, you should have Microsoft SQL Server Analysis Services OLE DB 8.0 (or later) 
            ' installed on your system. You can get the latest version of this provider here: 
            ' http://www.microsoft.com/en-us/download/details.aspx?id=16978#ASOLEDB
            Dim statusField As DevExpress.XtraPivotGrid.PivotGridField = New DevExpress.XtraPivotGrid.PivotGridField() With {.DataBinding = New DevExpress.XtraPivotGrid.DataSourceColumnBinding("[Measures].[Internet Revenue Status]"), .Area = DevExpress.XtraPivotGrid.PivotArea.DataArea, .AreaIndex = 2, .Caption = "Status", .Name = "fieldStatus"}
            Dim quarterField As DevExpress.XtraPivotGrid.PivotGridField = New DevExpress.XtraPivotGrid.PivotGridField() With {.DataBinding = New DevExpress.XtraPivotGrid.DataSourceColumnBinding("[Date].[Fiscal].[Fiscal Quarter]"), .Area = DevExpress.XtraPivotGrid.PivotArea.RowArea, .AreaIndex = 2, .Caption = "Fiscal Quarter", .Name = "pivotGridField"}
            pivotGridControl.Fields.AddRange({quarterField, statusField})
            If Not DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper.ConnectToAdventureWorks(pivotGridControl, False) Then Return
            Dim ddlStatusGraphics As DevExpress.XtraEditors.ComboBoxEdit = New DevExpress.XtraEditors.ComboBoxEdit() With {.Parent = pivotGridControl.Parent, .Dock = System.Windows.Forms.DockStyle.Top}
            ddlStatusGraphics.Properties.Items.AddRange({DevExpress.XtraPivotGrid.PivotKPIGraphic.None, DevExpress.XtraPivotGrid.PivotKPIGraphic.Cylinder, DevExpress.XtraPivotGrid.PivotKPIGraphic.ReversedGauge, DevExpress.XtraPivotGrid.PivotKPIGraphic.Faces})
            ddlStatusGraphics.SelectedIndex = 1
            AddHandler ddlStatusGraphics.SelectedIndexChanged, Sub(s, e)
                Dim field As DevExpress.XtraPivotGrid.PivotGridField = pivotGridControl.Fields("[Measures].[Internet Revenue Status]")
                If field IsNot Nothing Then field.KPIGraphic = CType(ddlStatusGraphics.SelectedItem, DevExpress.XtraPivotGrid.PivotKPIGraphic)
            End Sub
        End Sub

        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleCase("OLAP Custom Totals", New System.Type() {GetType(DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper)})>
        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleUnderlineTokens("CustomTotals", "PivotSummaryType")>
        Public Sub OlapCustomTotals(ByVal pivotGridControl As DevExpress.XtraPivotGrid.PivotGridControl)
            ' To run this example, you should have Microsoft SQL Server Analysis Services OLE DB 8.0 (or later) 
            ' installed on your system. You can get the latest version of this provider here: 
            ' http://www.microsoft.com/en-us/download/details.aspx?id=16978#ASOLEDB
            If DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper.ConnectToAdventureWorks(pivotGridControl, True) Then
                Dim categoriesField = pivotGridControl.Fields(DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper.CategoriesFieldName)
                categoriesField.TotalsVisibility = DevExpress.XtraPivotGrid.PivotTotalsVisibility.CustomTotals
                categoriesField.CustomTotals.Add(DevExpress.Data.PivotGrid.PivotSummaryType.Max)
                categoriesField.CustomTotals.Add(DevExpress.Data.PivotGrid.PivotSummaryType.Min)
                categoriesField.CustomTotals.Add(DevExpress.Data.PivotGrid.PivotSummaryType.Count)
                categoriesField.ExpandValueAsync("Beverages")
            End If
        End Sub

#Region "Helpers"
        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleNestedClass>
        Public NotInheritable Class OLAPHelper

            Public Const CategoriesFieldName As String = "[Product].[Product Categories].[Category]"

            Public Const OrderQuantityFieldName As String = "[Measures].[Order Quantity]"

            Const AdventureWorksConnectionString As String = "Provider=msolap;Data Source=https://demos.devexpress.com/Services/OLAP/msmdpump.dll;" & "Initial Catalog=Adventure Works DW Standard Edition 2026;Cube Name=Adventure Works;"

            Public Shared Function ConnectToAdventureWorks(ByVal pivotGridControl As DevExpress.XtraPivotGrid.PivotGridControl, ByVal configureFields As Boolean) As Boolean
                Dim connectionError As Boolean = False
                Dim onQueryException As DevExpress.XtraPivotGrid.PivotQueryExceptionEventHandler = Sub(s, e) connectionError = connectionError OrElse TypeOf e.Exception Is DevExpress.XtraPivotGrid.Data.OLAPConnectionException
                AddHandler pivotGridControl.QueryException, onQueryException
                Try
                    pivotGridControl.BeginUpdate()
                    pivotGridControl.OLAPDataProvider = DevExpress.XtraPivotGrid.OLAPDataProvider.Xmla
                    pivotGridControl.OLAPConnectionString = DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper.AdventureWorksConnectionString
                    pivotGridControl.EndUpdate()
                Finally
                    RemoveHandler pivotGridControl.QueryException, onQueryException
                End Try

                If connectionError Then
                    pivotGridControl.OLAPConnectionString = Nothing
                    pivotGridControl.Enabled = False
                    Return False
                End If

                If configureFields Then Call DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper.ConfigureSampleFields(pivotGridControl)
                Return True
            End Function

            Private Shared Sub ConfigureSampleFields(ByVal pivotGridControl As DevExpress.XtraPivotGrid.PivotGridControl)
                pivotGridControl.BeginUpdate()
                pivotGridControl.RetrieveFields(DevExpress.XtraPivotGrid.PivotArea.FilterArea, False)
                For Each field As DevExpress.XtraPivotGrid.PivotGridField In pivotGridControl.Fields
                    field.SortMode = DevExpress.XtraPivotGrid.PivotSortMode.None
                Next

                pivotGridControl.EndUpdate()
                Dim fieldQuantity As DevExpress.XtraPivotGrid.PivotGridField = pivotGridControl.Fields(DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper.OrderQuantityFieldName)
                If fieldQuantity IsNot Nothing Then
                    fieldQuantity.Visible = True
                    fieldQuantity.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea
                End If

                Dim fieldCategories As DevExpress.XtraPivotGrid.PivotGridField = pivotGridControl.Fields(DevExpress.XtraPivotGrid.Demos.CodeExamples.OLAPIntegration.OLAPHelper.CategoriesFieldName)
                If fieldCategories IsNot Nothing Then
                    fieldCategories.Visible = True
                    fieldCategories.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea
                End If

                If fieldCategories IsNot Nothing AndAlso fieldQuantity IsNot Nothing Then fieldCategories.ExpandAll()
            End Sub
        End Class

        <DevExpress.DXperience.Demos.CodeDemo.CodeExampleNestedClass>
        Public Class OLAPDrillDownForm
            Inherits DevExpress.XtraEditors.XtraForm

            Private ReadOnly dataSource As DevExpress.XtraPivotGrid.PivotDrillDownDataSource

            Public Sub New(ByVal dataSource As DevExpress.XtraPivotGrid.PivotDrillDownDataSource)
                Me.dataSource = dataSource
                Me.Text = "Drill Down"
                Me.SuspendLayout()
                Me.AutoScaleDimensions = New System.Drawing.SizeF(6F, 13F)
                Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
                Me.ClientSize = New System.Drawing.Size(720, 480)
                Me.ShowInTaskbar = False
                Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
                Dim gridControl As DevExpress.XtraGrid.GridControl = New DevExpress.XtraGrid.GridControl() With {.Dock = System.Windows.Forms.DockStyle.Fill}
                Dim gridView As DevExpress.XtraGrid.Views.Grid.GridView = New DevExpress.XtraGrid.Views.Grid.GridView(gridControl)
                gridView.OptionsView.ShowGroupPanel = False
                gridControl.MainView = gridView
                gridControl.DataSource = dataSource
                Me.Controls.Add(gridControl)
                Me.ResumeLayout(False)
            End Sub

            Public Overloads Sub ShowDialog()
                If Me.dataSource.RowCount = 0 Then
                    Call DevExpress.XtraEditors.XtraMessageBox.Show("DrillDown doesn't contain results")
                Else
                    MyBase.ShowDialog()
                End If
            End Sub
        End Class
#End Region
    End Module
End Namespace
