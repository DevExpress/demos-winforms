Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports DevExpress.DXperience.Demos
Imports DevExpress.Utils.Extensions
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base

Namespace DevExpress.XtraGrid.Demos

    Public Partial Class DateTimeOffsetValues
        Inherits TutorialControl

        Private ReadOnly allFlights As List(Of Flight)

        Public Sub New()
            InitializeComponent()
            allFlights = GenerateFlights()
            InitDestinations()
            InitAirports()
            If Not MainFormHelper.TakeScreens Then
                gridView1.ActiveFilterString = $"[{colDeparture.FieldName}] >= LocalDateTimeOffsetToday()"
            End If
        '<gridControl1>
        ' 
        ' ~Assign a RepositoryItemDateEdit with the DateTimeOffset mask to the Arrival column:
        ' ~Note: this design-time code is intended for demonstration purposes only.
        ' var dateEdit = new RepositoryItemDateEdit();
        ' dateEdit.MaskSettings.Configure<MaskSettings.DateTimeOffset>();
        ' colArrival.ColumnEdit = dateEdit;
        ' ~Set the time zone for this GridControl (the demo sets it when you select an airport):
        ' gridControl1.TimeZoneId = "Asia/Tokyo"; // Windows or IANA ID
        ' ~Set the time zone for the entire application (call once at startup, before Application.Run()):
        ' WindowsFormsSettings.TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
        ' 
        '</gridControl1>
        End Sub

        Protected Overrides ReadOnly Property WhatsThisCodeFileNames As String()
            Get
                Return New String() {"DateTimeOffsetValues"}
            End Get
        End Property

        Protected Overrides ReadOnly Property WhatsThisXMLFileName As String
            Get
                Return "DateTimeOffsetValues"
            End Get
        End Property

        Public Overrides ReadOnly Property ExportView As BaseView
            Get
                Return gridControl1.MainView
            End Get
        End Property

        Private Sub InitDestinations()
            For Each destination As Airport In GetAirports()
                Dim flagIndex As Integer = flagImageCollection.Images.IndexOf(Function(image) Equals(image.ImageKey, "country" & destination.CountryCode))
                repositoryItemImageComboBox1.Items.Add(New ImageComboBoxItem(destination.Name, destination.Code, flagIndex))
            Next
        End Sub

        Private Sub InitAirports()
            Dim hubs As Airport() = GetHubs()
            airportsEdit.Properties.DataSource = hubs
            airportsEdit.Properties.DisplayMember = NameOf(Airport.DisplayText)
            airportsEdit.Properties.Columns.Add(New LookUpColumnInfo(NameOf(Airport.DisplayText)))
            airportsEdit.EditValue = hubs(0)
        End Sub

        '<airportsEdit>
        ' ~Set the grid's time zone when a user selects an airport: 
        Private Sub airportsEdit_EditValueChanged(ByVal sender As Object, ByVal e As EventArgs)
            Dim airport As Airport = CType(airportsEdit.EditValue, Airport)
            gridView1.BeginDataUpdate()
            Try
                gridControl1.TimeZone = airport.Zone
                gridControl1.DataSource = GetDepartures(airport.Code)
            Finally
                gridView1.EndDataUpdate()
            End Try

            gridView1.ExpandAllGroups()
        End Sub

        '</airportsEdit>
        Private Function GetDepartures(ByVal airportCode As String) As List(Of Flight)
            Return allFlights.Where(Function(flight) Equals(flight.Origin, airportCode)).ToList()
        End Function

        Private Sub gridView1_CustomDrawCell(ByVal sender As Object, ByVal e As RowCellCustomDrawEventArgs)
            If Not gridView1.IsDataRow(e.RowHandle) OrElse Not(TypeOf e.CellValue Is DateTimeOffset) Then Return
            Dim cellValue As DateTimeOffset = CType(e.CellValue, DateTimeOffset)
            e.DisplayText = String.Empty
            e.DefaultDraw()
            ' Converting the time to the selected time zone is done manually, since CustomDrawCell is used.
            ' When the default DisplayFormat is used, the conversion happens automatically.
            Dim displayZonedTime As Boolean = e.Column IsNot colArrivalDestinationTime
            If displayZonedTime Then
                Dim activeTimeZone As TimeZoneInfo = If(gridControl1.TimeZone, WindowsFormsSettings.GetTimeZoneInfo())
                cellValue = TimeZoneInfo.ConvertTime(cellValue, activeTimeZone)
            End If

            Dim dateHidden As Boolean = displayZonedTime AndAlso e.Column.GroupIndex >= 0 AndAlso (e.Column.GroupInterval = ColumnGroupInterval.Date OrElse e.Column.GroupInterval = ColumnGroupInterval.Default)
            e.DrawHtml(htmlTemplateGridCell, Sub(args)
                args.SetFieldValue("Date", cellValue.ToString("d MMM"))
                args.SetFieldValue("Time", cellValue.ToString("HH:mm"))
                args.SetFieldValue("Offset", cellValue.ToString("zzz"))
                args.SetFieldValue("DateHidden", dateHidden)
            End Sub)
            e.Handled = True
        End Sub
    End Class
End Namespace
