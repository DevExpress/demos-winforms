using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.DXperience.Demos;
using DevExpress.Utils.Extensions;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;

namespace DevExpress.XtraGrid.Demos {
    public partial class DateTimeOffsetValues : TutorialControl {
        readonly List<Flight> allFlights;
        public DateTimeOffsetValues() {
            InitializeComponent();
            allFlights = FlightDataGenerator.GenerateFlights();
            InitDestinations();
            InitAirports();
            if(!MainFormHelper.TakeScreens) {
                gridView1.ActiveFilterString = $"[{colDeparture.FieldName}] >= LocalDateTimeOffsetToday()";
            }
            //<gridControl1>
            /*
            ~Assign a RepositoryItemDateEdit with the DateTimeOffset mask to the Arrival column:
            ~Note: this design-time code is intended for demonstration purposes only.
            var dateEdit = new RepositoryItemDateEdit();
            dateEdit.MaskSettings.Configure<MaskSettings.DateTimeOffset>();
            colArrival.ColumnEdit = dateEdit;
            ~Set the time zone for this GridControl (the demo sets it when you select an airport):
            gridControl1.TimeZoneId = "Asia/Tokyo"; // Windows or IANA ID
            ~Set the time zone for the entire application (call once at startup, before Application.Run()):
            WindowsFormsSettings.TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
            */
            //</gridControl1>
        }
        protected override string[] WhatsThisCodeFileNames {
            get { return new string[] { "DateTimeOffsetValues" }; }
        }
        protected override string WhatsThisXMLFileName {
            get { return "DateTimeOffsetValues"; }
        }
        public override BaseView ExportView { get { return gridControl1.MainView; } }
        void InitDestinations() {
            foreach(Airport destination in FlightDataGenerator.GetAirports()) {
                int flagIndex = flagImageCollection.Images.IndexOf(image => image.ImageKey == "country" + destination.CountryCode);
                repositoryItemImageComboBox1.Items.Add(new ImageComboBoxItem(destination.Name, destination.Code, flagIndex));
            }
        }
        void InitAirports() {
            Airport[] hubs = FlightDataGenerator.GetHubs();
            airportsEdit.Properties.DataSource = hubs;
            airportsEdit.Properties.DisplayMember = nameof(Airport.DisplayText);
            airportsEdit.Properties.Columns.Add(new LookUpColumnInfo(nameof(Airport.DisplayText)));
            airportsEdit.EditValue = hubs[0];
        }
        //<airportsEdit>
        /* ~Set the grid's time zone when a user selects an airport: */
        void airportsEdit_EditValueChanged(object sender, EventArgs e) {
            Airport airport = (Airport)airportsEdit.EditValue;
            gridView1.BeginDataUpdate();
            try {
                gridControl1.TimeZone = airport.Zone;
                gridControl1.DataSource = GetDepartures(airport.Code);
            }
            finally { gridView1.EndDataUpdate(); }
            gridView1.ExpandAllGroups();
        }
        //</airportsEdit>
        List<Flight> GetDepartures(string airportCode) {
            return allFlights.Where(flight => flight.Origin == airportCode).ToList();
        }
        void gridView1_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e) {
            if(!gridView1.IsDataRow(e.RowHandle) || !(e.CellValue is DateTimeOffset))
                return;
            DateTimeOffset cellValue = (DateTimeOffset)e.CellValue;
            e.DisplayText = string.Empty;
            e.DefaultDraw();
            // Converting the time to the selected time zone is done manually, since CustomDrawCell is used.
            // When the default DisplayFormat is used, the conversion happens automatically.
            bool displayZonedTime = e.Column != colArrivalDestinationTime;
            if(displayZonedTime) {
                TimeZoneInfo activeTimeZone = gridControl1.TimeZone ?? WindowsFormsSettings.GetTimeZoneInfo();
                cellValue = TimeZoneInfo.ConvertTime(cellValue, activeTimeZone);
            }
            bool dateHidden = displayZonedTime
                && e.Column.GroupIndex >= 0
                && (e.Column.GroupInterval == ColumnGroupInterval.Date || e.Column.GroupInterval == ColumnGroupInterval.Default);
            e.DrawHtml(htmlTemplateGridCell, args => {
                args.SetFieldValue("Date", cellValue.ToString("d MMM"));
                args.SetFieldValue("Time", cellValue.ToString("HH:mm"));
                args.SetFieldValue("Offset", cellValue.ToString("zzz"));
                args.SetFieldValue("DateHidden", dateHidden);
            });
            e.Handled = true;
        }
    }
}
