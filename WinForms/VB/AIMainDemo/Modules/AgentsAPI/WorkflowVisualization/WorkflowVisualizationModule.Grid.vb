#If NET
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using DevExpress.AI.Demos.Agents.WorkflowVisualization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace DevExpress.AI.Demos {
    partial class WorkflowVisualizationModule {
        readonly Dictionary<string, Rectangle> linkBounds = new Dictionary<string, Rectangle>();

        // The status icons are glyphs of the Windows icon font: Segoe Fluent Icons in Windows 11, Segoe MDL2 Assets in Windows 10.
        static readonly FontFamily IconFontFamily = new FontFamily(FontFamily.Families.Any(family => family.Name == "Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets");
        static readonly StringFormat CenteredFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        const string InProgressIcon = "\uF16A";
        const string WaitingForEmployeeIcon = "\uE932";
        const string WaitingForManagerIcon = "\uE823";
        const string ApprovedIcon = "\uE19F";
        const string RejectedIcon = "\uEA39";
        const string OrderedIcon = "\uE930";
        const string CancelledIcon = "\uE74D";

        void RefreshRequests() {
            if(IsDisposed)
                return;
            gridView.BeginDataUpdate();
            try {
                rows.Clear();
                rows.AddRange(store.GetRequests());
            }
            finally {
                gridView.EndDataUpdate();
            }
        }

        void OnCustomDrawCell(object sender, RowCellCustomDrawEventArgs e) {
            if(!(gridView.GetRow(e.RowHandle) is PurchaseRequestRecord record))
                return;
            if(e.Column == colStatus) {
                DrawStatus(e, record);
                e.Handled = true;
            }
            else if(e.Column == colWorkflow) {
                DrawWorkflowStatus(e, record);
                e.Handled = true;
            }
        }

        // The icon is filled as a path: a glyph drawn as text snaps to the pixel grid, and a small circle looks uneven.
        void DrawStatus(RowCellCustomDrawEventArgs e, PurchaseRequestRecord record) {
            e.DisplayText = string.Empty;
            e.DefaultDraw();
            using(var path = new GraphicsPath()) {
                path.AddString(GetStatusIcon(record), IconFontFamily, (int)FontStyle.Regular, e.Appearance.Font.Height, e.Bounds, CenteredFormat);
                SmoothingMode smoothingMode = e.Cache.SmoothingMode;
                e.Cache.SmoothingMode = SmoothingMode.AntiAlias;
                e.Cache.FillPath(e.Cache.GetSolidBrush(GetStatusColor(record)), path);
                e.Cache.SmoothingMode = smoothingMode;
            }
        }

        static string GetStatusIcon(PurchaseRequestRecord record) {
            if(record.LiveState == WorkflowLiveState.Running)
                return InProgressIcon;
            if(record.Status == PurchaseRequestStatus.Rejected)
                return RejectedIcon;
            if(record.Status == PurchaseRequestStatus.Approved)
                return ApprovedIcon;
            if(record.IsWaitingForEmployee)
                return WaitingForEmployeeIcon;
            switch(record.Status) {
                case PurchaseRequestStatus.Ordered:
                    return OrderedIcon;
                case PurchaseRequestStatus.WaitingForApproval:
                    return WaitingForManagerIcon;
                case PurchaseRequestStatus.Cancelled:
                    return CancelledIcon;
                default:
                    return InProgressIcon;
            }
        }

        static Color GetStatusColor(PurchaseRequestRecord record) {
            if(record.LiveState == WorkflowLiveState.Running)
                return DXSkinColors.FillColors.Question;
            if(record.Status == PurchaseRequestStatus.Rejected)
                return DXSkinColors.FillColors.Danger;
            if(record.Status == PurchaseRequestStatus.Approved)
                return DXSkinColors.FillColors.Success;
            if(record.IsWaitingForEmployee)
                return DXSkinColors.FillColors.Warning;
            switch(record.Status) {
                case PurchaseRequestStatus.Ordered:
                    return DXSkinColors.FillColors.Success;
                case PurchaseRequestStatus.Cancelled:
                    return DXSkinColors.FillColors.Danger;
                default:
                    return DXSkinColors.FillColors.Question;
            }
        }

        void OnGetToolTipInfo(object sender, DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs e) {
            if(e.SelectedControl != gridControl)
                return;
            GridHitInfo hitInfo = gridView.CalcHitInfo(e.ControlMousePosition);
            if(hitInfo.InRowCell && hitInfo.Column == colStatus && gridView.GetRow(hitInfo.RowHandle) is PurchaseRequestRecord record)
                e.Info = new DevExpress.Utils.ToolTipControlInfo(record.Id, record.Status);
        }

        // The grid gets the same text as the column's value, so the column's best fit takes it into account.
        void OnCustomUnboundColumnData(object sender, CustomColumnDataEventArgs e) {
            if(e.Column == colWorkflow && e.IsGetData && e.Row is PurchaseRequestRecord record) {
                string text = GetWorkflowState(record, out string link);
                e.Value = link != null ? text + "   " + link : text;
            }
        }

        string GetWorkflowState(PurchaseRequestRecord record, out string link) {
            link = record.CanOpen && record.Id != currentRequestId ? "Open" : null;
            if(record.LiveState == WorkflowLiveState.Running) {
                link = null;
                return "Running…";
            }
            if(record.IsWaitingForEmployee) {
                if(record.Status == PurchaseRequestStatus.Approved || record.Status == PurchaseRequestStatus.Rejected)
                    return record.Status + ". Waiting for your input";
                return "Waiting for your input";
            }
            if(record.IsWaitingForManager)
                return $"Approval pending ({PurchaseFormat.Countdown(record.ReplyDueUtc.Value - DateTime.UtcNow)})";
            if(record.Status == PurchaseRequestStatus.Ordered)
                return "Completed";
            return "—";
        }

        void DrawWorkflowStatus(RowCellCustomDrawEventArgs e, PurchaseRequestRecord record) {
            string text = GetWorkflowState(record, out string link);
            e.DisplayText = text;
            e.DefaultDraw();
            linkBounds.Remove(record.Id);
            if(link == null)
                return;
            // The link goes after the text, with the indent the grid gives the text in a cell.
            var viewInfo = (TextEditViewInfo)((GridCellInfo)e.Cell).ViewInfo;
            int textLeft = e.Bounds.X + viewInfo.MaskBoxRect.X - viewInfo.Bounds.X;
            Font linkFont = e.Cache.GetFont(e.Appearance.Font, FontStyle.Underline);
            Size linkSize = Size.Ceiling(e.Cache.CalcTextSize(link, linkFont));
            int x = textLeft + Size.Ceiling(e.Cache.CalcTextSize(text, e.Appearance.Font)).Width + 10;
            int y = e.Bounds.Y + (e.Bounds.Height - linkSize.Height) / 2;
            Color linkColor = store.IsResponding ? DXSkinColors.ForeColors.DisabledText : DXSkinColors.FillColors.Primary;
            e.Cache.DrawString(link, linkFont, e.Cache.GetSolidBrush(linkColor), new Point(x, y));
            linkBounds[record.Id] = new Rectangle(x, y, linkSize.Width, linkSize.Height);
        }

        void OnRowStyle(object sender, RowStyleEventArgs e) {
            if(!(gridView.GetRow(e.RowHandle) is PurchaseRequestRecord record) || record.LiveState == WorkflowLiveState.Running)
                return;
            Color color;
            if(record.Status == PurchaseRequestStatus.Rejected)
                color = DXSkinColors.FillColors.Danger;
            else if(record.Status == PurchaseRequestStatus.Approved)
                color = DXSkinColors.FillColors.Success;
            else if(record.IsWaitingForEmployee)
                color = DXSkinColors.FillColors.Warning;
            else if(record.Status == PurchaseRequestStatus.WaitingForApproval)
                color = DXSkinColors.FillColors.Question;
            else
                return;
            e.Appearance.BackColor = Color.FromArgb(26, color);
            e.HighPriority = true;
        }

        void OnGridMouseUp(object sender, MouseEventArgs e) {
            string requestId = GetRequestLinkAt(e.Location);
            if(requestId != null)
                OpenRequest(requestId);
        }

        void OnGridMouseMove(object sender, MouseEventArgs e) {
            bool overLink = !store.IsResponding && GetRequestLinkAt(e.Location) != null;
            gridControl.Cursor = overLink ? Cursors.Hand : Cursors.Default;
        }

        string GetRequestLinkAt(Point point) {
            GridHitInfo hitInfo = gridView.CalcHitInfo(point);
            if(hitInfo.InRowCell && hitInfo.Column == colWorkflow && gridView.GetRow(hitInfo.RowHandle) is PurchaseRequestRecord record
                && linkBounds.TryGetValue(record.Id, out Rectangle bounds) && bounds.Contains(point))
                return record.Id;
            return null;
        }
    }
}
#End If
