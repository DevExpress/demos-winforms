namespace DevExpress.XtraPivotGrid.Demos.CodeExamples {
    using System.Data;
    using System.Windows.Forms;
    using DevExpress.DXperience.Demos.CodeDemo;
    using DevExpress.XtraEditors;
    using DevExpress.XtraPivotGrid;
    using DevExpress.Utils;
    using DevExpress.XtraGrid;
    using DevExpress.XtraGrid.Views.Grid;
    using DevExpress.XtraPivotGrid.Data;
    using System;
    using System.IO;
    using DevExpress.Data.PivotGrid;
    using System.Threading;
    using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;

    [CodeExampleClass("OLAP", "OLAPIntegration.cs")]
    public static class OLAPIntegration {
        [CodeExampleSetUp]
        public static object[] SetUp(XtraUserControl sampleHost) {
            PivotGridControl pivotGridControl = new PivotGridControl();

            pivotGridControl.BeginInit();
            pivotGridControl.Dock = DockStyle.Fill;
            pivotGridControl.OptionsBehavior.UseAsyncMode = true;
            pivotGridControl.OptionsView.ShowColumnTotals = false;
            pivotGridControl.OptionsCustomization.AllowFilterBySummary = false;
            pivotGridControl.EndInit();

            pivotGridControl.Parent = sampleHost;
            return new object[] { pivotGridControl };
        }
        [CodeExampleTearDown]
        public static void TearDown(XtraUserControl sampleHost) {
            (sampleHost.Controls[0] as PivotGridControl).Dispose();
        }
#if !NET
        [CodeExampleCase("OLAP Drill Down", new Type[] { typeof(OLAPHelper), typeof(OLAPDrillDownForm) })]
        [CodeExampleUnderlineTokens("CreateDrillDownDataSource", "OLAPDrillDownForm")]
        public static void OLAPDrillDown(PivotGridControl pivotGridControl) {
            // To run this example, you should have Microsoft SQL Server Analysis Services OLE DB 8.0 (or later) 
            // installed on your system. You can get the latest version of this provider here: 
            // http://www.microsoft.com/en-us/download/details.aspx?id=16978#ASOLEDB
            pivotGridControl.CellDoubleClick += async (s, e) => {
                try {
                    pivotGridControl.LoadingPanelVisible = true;
                    PivotDrillDownDataSource ds = await e.CreateDrillDownDataSourceAsync();
                    pivotGridControl.LoadingPanelVisible = false;
                    using(OLAPDrillDownForm form = new OLAPDrillDownForm(ds))
                        form.ShowDialog();
                } catch(Exception ex) {
                    pivotGridControl.LoadingPanelVisible = false;
                    XtraMessageBox.Show(ex.Message);
                }
            };
            if(!OLAPHelper.ConnectToAdventureWorks(pivotGridControl, true))
                return;
        }
#endif
        [CodeExampleCase("OLAP KPI", new Type[] { typeof(OLAPHelper) })]
        [CodeExampleUnderlineTokens("KPIGraphic")]
        public static void OLAPKPI(PivotGridControl pivotGridControl) {
            // To run this example, you should have Microsoft SQL Server Analysis Services OLE DB 8.0 (or later) 
            // installed on your system. You can get the latest version of this provider here: 
            // http://www.microsoft.com/en-us/download/details.aspx?id=16978#ASOLEDB
            PivotGridField statusField = new PivotGridField() { DataBinding = new DataSourceColumnBinding("[Measures].[Internet Revenue Status]"), Area = PivotArea.DataArea, AreaIndex = 2, Caption = "Status", Name = "fieldStatus" };
            PivotGridField quarterField = new PivotGridField() { DataBinding = new DataSourceColumnBinding("[Date].[Fiscal].[Fiscal Quarter]"), Area = PivotArea.RowArea, AreaIndex = 2, Caption = "Fiscal Quarter", Name = "pivotGridField" };
            pivotGridControl.Fields.AddRange(new[] { quarterField, statusField });

            if(!OLAPHelper.ConnectToAdventureWorks(pivotGridControl, false))
                return;

            ComboBoxEdit ddlStatusGraphics = new ComboBoxEdit() { Parent = pivotGridControl.Parent, Dock = DockStyle.Top };
            ddlStatusGraphics.Properties.Items.AddRange(new[] { PivotKPIGraphic.None, PivotKPIGraphic.Cylinder, PivotKPIGraphic.ReversedGauge, PivotKPIGraphic.Faces });
            ddlStatusGraphics.SelectedIndex = 1;

            ddlStatusGraphics.SelectedIndexChanged += (s, e) => {
                PivotGridField field = pivotGridControl.Fields["[Measures].[Internet Revenue Status]"];
                if(field != null)
                    field.KPIGraphic = (PivotKPIGraphic)ddlStatusGraphics.SelectedItem;
            };
        }
        [CodeExampleCase("OLAP Custom Totals", new Type[] { typeof(OLAPHelper) })]
        [CodeExampleUnderlineTokens("CustomTotals", "PivotSummaryType")]
        public static void OlapCustomTotals(PivotGridControl pivotGridControl) {
            // To run this example, you should have Microsoft SQL Server Analysis Services OLE DB 8.0 (or later) 
            // installed on your system. You can get the latest version of this provider here: 
            // http://www.microsoft.com/en-us/download/details.aspx?id=16978#ASOLEDB
            if(OLAPHelper.ConnectToAdventureWorks(pivotGridControl, true)) {
                var categoriesField = pivotGridControl.Fields[OLAPHelper.CategoriesFieldName];
                categoriesField.TotalsVisibility = PivotTotalsVisibility.CustomTotals;
                categoriesField.CustomTotals.Add(PivotSummaryType.Max);
                categoriesField.CustomTotals.Add(PivotSummaryType.Min);
                categoriesField.CustomTotals.Add(PivotSummaryType.Count);
                categoriesField.ExpandValueAsync("Beverages");
            }
        }
        #region Helpers
        [CodeExampleNestedClass]
        public static class OLAPHelper {
            public const string CategoriesFieldName = "[Product].[Product Categories].[Category]";
            public const string OrderQuantityFieldName = "[Measures].[Order Quantity]";
            const string AdventureWorksConnectionString = "Provider=msolap;Data Source=https://demos.devexpress.com/Services/OLAP/msmdpump.dll;" +
                "Initial Catalog=Adventure Works DW Standard Edition 2026;Cube Name=Adventure Works;";

            public static bool ConnectToAdventureWorks(PivotGridControl pivotGridControl, bool configureFields) {
                bool connectionError = false;
                PivotQueryExceptionEventHandler onQueryException = (s, e) => {
                    connectionError = connectionError || e.Exception is OLAPConnectionException;
                };
                pivotGridControl.QueryException += onQueryException;
                try {
                    pivotGridControl.BeginUpdate();
                    pivotGridControl.OLAPDataProvider = OLAPDataProvider.Xmla;
                    pivotGridControl.OLAPConnectionString = AdventureWorksConnectionString;
                    pivotGridControl.EndUpdate();
                } finally {
                    pivotGridControl.QueryException -= onQueryException;
                }
                if(connectionError) {
                    pivotGridControl.OLAPConnectionString = null;
                    pivotGridControl.Enabled = false;
                    return false;
                }
                if(configureFields)
                    ConfigureSampleFields(pivotGridControl);
                return true;
            }
            static void ConfigureSampleFields(PivotGridControl pivotGridControl) {
                pivotGridControl.BeginUpdate();
                pivotGridControl.RetrieveFields(PivotArea.FilterArea, false);
                foreach(PivotGridField field in pivotGridControl.Fields)
                    field.SortMode = PivotSortMode.None;
                pivotGridControl.EndUpdate();
                PivotGridField fieldQuantity = pivotGridControl.Fields[OrderQuantityFieldName];
                if(fieldQuantity != null) {
                    fieldQuantity.Visible = true;
                    fieldQuantity.Area = PivotArea.DataArea;
                }
                PivotGridField fieldCategories = pivotGridControl.Fields[CategoriesFieldName];
                if(fieldCategories != null) {
                    fieldCategories.Visible = true;
                    fieldCategories.Area = PivotArea.RowArea;
                }
                if(fieldCategories != null && fieldQuantity != null)
                    fieldCategories.ExpandAll();
            }
        }
        [CodeExampleNestedClass]
        public class OLAPDrillDownForm : XtraForm {
            readonly PivotDrillDownDataSource dataSource;
            public OLAPDrillDownForm(PivotDrillDownDataSource dataSource) {
                this.dataSource = dataSource;
                Text = "Drill Down";
                SuspendLayout();
                AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                AutoScaleMode = AutoScaleMode.Font;
                ClientSize = new System.Drawing.Size(720, 480);
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.CenterParent;
                GridControl gridControl = new GridControl() { Dock = DockStyle.Fill };
                GridView gridView = new GridView(gridControl);
                gridView.OptionsView.ShowGroupPanel = false;
                gridControl.MainView = gridView;
                gridControl.DataSource = dataSource;
                Controls.Add(gridControl);
                ResumeLayout(false);
            }
            public new void ShowDialog() {
                if(dataSource.RowCount == 0)
                    XtraMessageBox.Show("DrillDown doesn't contain results");
                else
                    base.ShowDialog();
            }
        }
        #endregion
    }
}
