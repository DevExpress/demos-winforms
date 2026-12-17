using System;
using DevExpress.IconLibrary;
using System.ComponentModel;
using System.Drawing;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.Preview;

namespace DevExpress.DevAV {
    public partial class ReportPreviewControl : XtraUserControl {
        public ReportPreviewControl() {
            InitializeComponent();
            printPreviewBarItemWholePage.Glyph = null;
            printPreviewBarItemScale.Glyph = null;
            printPreviewBarItemMultiplePages.Glyph = null;
            printPreviewBarItemWholePage.ImageOptions.ImageUri.Uri = Icons.Scale;
            printPreviewBarItemMultiplePages.ImageOptions.ImageUri.Uri = Icons.DocumentCopy;
            printPreviewBarItemScale.ImageOptions.ImageUri.Uri = Icons.ExpandView;
        }
        public DocumentViewer DocumentViewer {
            get { return documentViewerCore; }
        }
        protected override void OnLoad(System.EventArgs e) {
            base.OnLoad(e);
            DocumentViewer.BackColor = ColorHelper.GetControlColor(LookAndFeel);
            LookAndFeel.StyleChanged += LookAndFeel_StyleChanged;
        }
        void LookAndFeel_StyleChanged(object sender, EventArgs e) {
            DocumentViewer.BackColor = ColorHelper.GetControlColor(LookAndFeel);
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public object DocumentSource {
            get { return documentViewerCore.DocumentSource; }
            set {
                if(!ReferenceEquals(documentViewerCore.DocumentSource, value)) {
                    documentViewerCore.DocumentSource = value;
                }
            }
        }
    }
}
