using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DevExpress.AIIntegration.WinForms;
using DevExpress.Data.Utils;
using DevExpress.DXperience.Demos;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;

namespace DevExpress.AI.Demos {
    public partial class SmartPasteAIModule : AITutorialControl {
        private const string LayoutCopyText = @"Payment: Amount - $123.00
Statement Date: 10/15/2024
Account #: 1332 4455 6
Name: John Smith
Contact: +1 123.456.7890
Email: John.SMITH@MyEmail.COM
Address:
- 123 Elm St Apt 4B
- New York, NY 10001";
        private const string GridCopyText = @"Transactions 
- HANARI CARNES LTD. - Invoice amount due: $123.00, due by 10/30/2024. Status: Processed ✅
- Que Delicia - Amount: $231.00 | Due date: 10/29/2024 | Not processed yet 
- Romero y tomillo - $369.00 required by 10/28/2024, Processed ✅ 
- Mere Paillard - Payment: $158.00, due: 10/31/2024, unprocessed 
- Eastern Delights has an outstanding balance of $97.00, which was due on 10/27/2024. Status: Processed ✅ ";
        private const string SchedulerCopyText = @"Weekly Meeting with Mike F. from the Marketing Department
Date & Time: Tomorrow at 3:30 PM (New York time)
Duration: 45 minutes
Location: Conference room, 33rd floor, HQ office
Topic: Finalizing the marketing budget for the new promo campaign

Agenda: 

- Share what was completed
- Discuss issues
- Review incomplete tasks/requirements 

Reminder: 1 hour before the meeting.";
        GridColumn colCompany;
        GridColumn colID;
        GridColumn colDate;
        GridColumn colPayment;
        GridColumn colProcessed;
        RepositoryItemComboBox companyEdit;
        SmartPasteDemoValueParser demoValueParser;

        public SmartPasteAIModule() {
            InitializeComponent();
            checkEditValueParser.AutoSizeInLayoutControl = true;
            InitLayoutControl();
            tabPane1_SelectedPageIndexChanged(tabPane1, EventArgs.Empty);
            UpdatePaddings();
            schedulerDataStorage1.Resources.Add(1, "Meeting Room \"Falcon\"");
            schedulerDataStorage1.Resources.Add(2, "Conference room");
        }

        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            gridControl1.ForceInitialize();
            InitGridControl();
            InitValueParser();
        }

        protected override void DoHide() {
            behaviorManager1.GetBehavior<SmartPasteBehavior>(layoutControl1)?.CloseOverlayForm();
            behaviorManager1.GetBehavior<SmartPasteBehavior>(gridView1)?.CloseOverlayForm();
            behaviorManager1.GetBehavior<SmartPasteSchedulerBehavior>(schedulerControl1)?.CloseOverlayForm();
            base.DoHide();
        }

        protected override void UpdatePaddings() {
            UpdateCopyPanelHeight();
        }
        void UpdateCopyPanelHeight() {
            int contentHeight = checkEditValueParser.Bounds.Bottom + labelControl3.Top;
            int panelBorders = sidePanel2.Height - sidePanel2.ClientSize.Height;
            sidePanel2.Height = contentHeight + panelBorders;
        }

        void InitLayoutControl() {
            foreach(BaseLayoutItem item in layoutControl1.Items)
                if(item is LayoutControlItem lci && lci.Control is TextEdit control)
                    control.KeyDown += LayoutControlProcessKeyDown;
            //
            var itemsDescriptions = new List<AIItemDescription>() {
                new AIItemDescription(layoutControlItem1, "The primary address line, which usually includes the street number and name (e.g., 123 Main St). Can include alphabetic and numeric characters."),
                new AIItemDescription(layoutControlItem2, "The secondary address line, which can include apartment or suite number (e.g., Apt 4B). This field is optional. Can include alphabetic and numeric characters."),
                new AIItemDescription(layoutControlItem3, "The city name. Only alphabetic characters are expected."),
                new AIItemDescription(layoutControlItem4, "The state, province, or region name or abbreviation. Only alphabetic characters are expected."),
                new AIItemDescription(layoutControlItem5, "The ZIP or postal code. Numeric characters and sometimes alphabetic characters (e.g., for Canadian postal codes) are expected."),
                new AIItemDescription(layoutControlItem6, "The first name of the recipient. Only alphabetic characters are expected."),
                new AIItemDescription(layoutControlItem7, "The last name of the recipient. Only alphabetic characters are expected."),
                new AIItemDescription(layoutControlItem8, "The phone number of the recipient in the format of (XXX) XXX-XXXX or similar. Only numeric characters and standard phone number formatting characters (e.g., parentheses, dashes, spaces) are expected."),
                new AIItemDescription(layoutControlItem10, "The email of the recipient.")
            };
            //
            var smartPasteBehavior = behaviorManager1.GetBehavior<SmartPasteBehavior>(layoutControl1);
            smartPasteBehavior.Properties.ItemDescriptions.AddRange(itemsDescriptions);
            layoutControl1.AllowCustomization = false;
        }

        void InitGridControl() {
            gridControl1.DataSource = SmartPasteDataHelper.GetData(10);
            // Obtain created columns.
            colCompany = gridView1.Columns["CompanyName"];
            colCompany.Caption = "Company Name";
            colID = gridView1.Columns["ID"];
            colDate = gridView1.Columns["DueDate"];
            colDate.Caption = "Due Date";
            colPayment = gridView1.Columns["Amount"];
            colPayment.Caption = "Amount";
            colProcessed = gridView1.Columns["Processed"];
            colProcessed.Caption = "Processed";

            // The Company column uses a ComboBox in-place editor that shows a list of available companies.
            companyEdit = new RepositoryItemComboBox();
            companyEdit.Items.AddRange(SmartPasteDataHelper.companies);
            gridControl1.RepositoryItems.Add(companyEdit);
            colCompany.ColumnEdit = companyEdit;

            // Hide a column.
            colID.Visible = false;

            gridControl1.MainView.InvalidValueException += ViewInvalidValueException;
            gridControl1.ProcessGridKey += GridControlProcessKeyDown;
            (gridControl1.MainView as GridView).FocusedRowHandle = 0;

            var itemsDescriptions = new List<AIItemDescription>() {
                new AIItemDescription(colPayment, "The total monetary value of the order, typically in USD."),
                new AIItemDescription(colDate, "The date by which the company expects the order to be fulfilled."),
                new AIItemDescription(colProcessed, "A Boolean value indicating whether the order has been processed.")
            };
            var smartPasteBehavior = behaviorManager1.GetBehavior<SmartPasteBehavior>(gridControl1.MainView);
            smartPasteBehavior.Properties.ItemDescriptions.AddRange(itemsDescriptions);
        }

        void InitValueParser() {
            demoValueParser = new SmartPasteDemoValueParser(emailEdit1.Properties, radioGroup1.Properties, companyEdit);
            UpdateValueParser();
        }
        void UpdateValueParser() {
            SmartPasteEditValueParser valueParser = SmartPasteEditValueParser.Default;
            if(checkEditValueParser.Checked)
                valueParser = demoValueParser;
            behaviorManager1.GetBehavior<SmartPasteBehavior>(layoutControl1).Properties.EditValueParser = valueParser;
            behaviorManager1.GetBehavior<SmartPasteBehavior>(gridControl1.MainView).Properties.EditValueParser = valueParser;
        }
        void checkEditValueParser_CheckedChanged(object sender, EventArgs e) {
            if(demoValueParser == null)
                return;
            UpdateValueParser();
        }
        void ViewInvalidValueException(object sender, InvalidValueExceptionEventArgs e) {
            e.ExceptionMode = DevExpress.XtraEditors.Controls.ExceptionMode.Ignore;
        }
        async void GridControlProcessKeyDown(object sender, KeyEventArgs e) {
            if(e.KeyData == (Keys.Control | Keys.Shift | Keys.V)) {
                e.Handled = true;
                var smartPasteBehavior = behaviorManager1.GetBehavior<SmartPasteBehavior>(gridControl1.MainView);
                await smartPasteBehavior.SmartPasteAsync();
            }
        }
        async void LayoutControlProcessKeyDown(object sender, KeyEventArgs e) {
            if(e.KeyData == (Keys.Control | Keys.Shift | Keys.V)) {
                e.Handled = true;
                var smartPasteBehavior = behaviorManager1.GetBehavior<SmartPasteBehavior>(layoutControl1);
                await smartPasteBehavior.SmartPasteAsync();
            }
        }
        void simpleButtonCopy_Click(object sender, EventArgs e) {
            SafeClipboardWin.Instance.SetText(memoEdit1.Text);
        }
        async void simpleButtonPaste_Click(object sender, EventArgs e) {
            var smartPasteBehavior = behaviorManager1.GetBehavior<SmartPasteBehavior>(layoutControl1);
            await smartPasteBehavior.SmartPasteAsync();
        }
        void tabPane1_SelectedPageIndexChanged(object sender, EventArgs e) {
            if(tabPane1.SelectedPage == layoutTabNavigationPage) {
                memoEdit1.Text = LayoutCopyText;
            }
            else if(tabPane1.SelectedPage == gridTabNavigationPage) {
                memoEdit1.Text = GridCopyText;
            }
            else {
                memoEdit1.Text = SchedulerCopyText;
            }
            // The Scheduler behavior does not use a value parser.
            if(checkEditValueParser != null)
                checkEditValueParser.Enabled = tabPane1.SelectedPage != schedulerControlTabNavigationPage;
        }
    }

    public class SmartPasteDemoValueParser : SmartPasteEditValueParser {
        readonly RepositoryItem emailItem;
        readonly RepositoryItem accountItem;
        readonly RepositoryItemComboBox companyItem;

        public SmartPasteDemoValueParser(RepositoryItem emailItem, RepositoryItem accountItem, RepositoryItemComboBox companyItem) {
            this.emailItem = emailItem;
            this.accountItem = accountItem;
            this.companyItem = companyItem;
        }

        public override object ParseEditValue(RepositoryItem repositoryItem, string value) {
            if(repositoryItem == null || string.IsNullOrEmpty(value))
                return base.ParseEditValue(repositoryItem, value);
            // Email addresses are case-insensitive. Store them in lower case.
            if(repositoryItem == emailItem)
                return value.Trim().ToLowerInvariant();
            // Account numbers can include group separators. Keep digits only.
            if(repositoryItem == accountItem)
                return GetAccountNumber(value);
            // The base parser converts an option number to a combo box item. If an AI service returns
            // a company name instead of an option number, find the closest item in the predefined list.
            if(repositoryItem == companyItem)
                return ParseCompany(value);
            return base.ParseEditValue(repositoryItem, value);
        }

        object ParseCompany(string value) {
            object parsedValue = base.ParseEditValue(companyItem, value);
            string companyName = Convert.ToString(parsedValue);
            if(IsPredefinedCompany(companyName))
                return parsedValue;
            return FindClosestCompany(companyName);
        }
        bool IsPredefinedCompany(string companyName) {
            foreach(object listItem in companyItem.Items) {
                if(string.Equals(Convert.ToString(listItem), companyName, StringComparison.Ordinal))
                    return true;
            }
            return false;
        }
        object FindClosestCompany(string companyName) {
            string normalizedName = NormalizeText(companyName);
            if(normalizedName.Length == 0)
                return companyName;
            foreach(object candidate in companyItem.Items) {
                string normalizedCandidate = NormalizeText(Convert.ToString(candidate));
                if(normalizedCandidate.Length == 0)
                    continue;
                if(normalizedCandidate.StartsWith(normalizedName, StringComparison.Ordinal) ||
                    normalizedName.StartsWith(normalizedCandidate, StringComparison.Ordinal))
                    return candidate;
            }
            return companyName;
        }
        static string NormalizeText(string value) {
            string decomposedValue = value.Normalize(NormalizationForm.FormD);
            StringBuilder normalizedValue = new StringBuilder(decomposedValue.Length);
            foreach(char decomposedSymbol in decomposedValue) {
                if(CharUnicodeInfo.GetUnicodeCategory(decomposedSymbol) == UnicodeCategory.NonSpacingMark)
                    continue;
                if(char.IsLetterOrDigit(decomposedSymbol))
                    normalizedValue.Append(char.ToLowerInvariant(decomposedSymbol));
            }
            return normalizedValue.ToString();
        }
        static string GetAccountNumber(string value) {
            string accountDigits = GetDigits(value);
            if(accountDigits.Length == 0)
                return value.Trim();
            return accountDigits;
        }
        static string GetDigits(string value) {
            StringBuilder digits = new StringBuilder(value.Length);
            foreach(char valueSymbol in value) {
                if(char.IsDigit(valueSymbol))
                    digits.Append(valueSymbol);
            }
            return digits.ToString();
        }
    }

    public class Record : INotifyPropertyChanged {
        public Record() { }
        int id;
        public int ID {
            get { return id; }
            set {
                if(id != value) {
                    id = value;
                    OnPropertyChanged();
                }
            }
        }
        string text;
        [DisplayName("Company")]
        public string CompanyName {
            get { return text; }
            set {
                if(text != value) {
                    if(string.IsNullOrEmpty(value))
                        throw new Exception();
                    text = value;
                    OnPropertyChanged();
                }
            }
        }
        decimal? val;
        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        [DisplayName("Payment")]
        public decimal? Amount {
            get { return val; }
            set {
                if(val != value) {
                    val = value;
                    OnPropertyChanged();
                }
            }
        }
        DateTime dt;
        [DisplayFormat(DataFormatString = "d")]
        public DateTime DueDate {
            get { return dt; }
            set {
                if(dt != value) {
                    dt = value;
                    OnPropertyChanged();
                }
            }
        }
        bool state;
        public bool Processed {
            get { return state; }
            set {
                if(state != value) {
                    state = value;
                    OnPropertyChanged();
                }
            }
        }
        public override string ToString() {
            return string.Format("ID = {0}, Text = {1}", ID, CompanyName);
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "") {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class SmartPasteDataHelper {
        public static string[] companies = new string[] { "Hanari Carnes", "Que Delicia", "Romero y tomillo", "Mere Paillarde",
            "Comércio Mineiro", "Reggiani Caseifici", "Maison Dewey", "Eastern Delights" };
        public static string[] items = new string[] { "Office Chairs", "Laptops", "Printer Ink", "Tables",
            "Paper" };
        public static BindingList<Record> GetData(int count) {
            BindingList<Record> records = new BindingList<Record>();
            var rnd = DevExpress.Data.Utils.NonCryptographicRandom.Default;
            for(int i = 0; i < count; i++) {
                int n = rnd.Next(10);
                var record = new Record() {
                    ID = i + 100,
                    CompanyName = companies[i % companies.Length],
                    DueDate = DateTime.Today.AddDays(n - 5),
                    Amount = i % 2 == 0 ? (i + 1) * 123 : i * 231,
                    Processed = i % 2 == 0,
                };
                records.Add(record);
            };
            return records;
        }
    }
}
