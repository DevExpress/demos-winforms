using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraTreeList;
using System;
using System.Drawing;

namespace DevExpress.AI.Demos {
    public partial class frmMain : DevExpress.DXperience.Demos.RibbonMainForm  {
        public frmMain()
            : base() {
            System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(GridControl).TypeHandle);
            System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(TreeList).TypeHandle);
            var descriptionPadding = gcDescription.Padding;
            gcDescription.Padding = new System.Windows.Forms.Padding(
                descriptionPadding.Left, descriptionPadding.Top / 2, descriptionPadding.Right, descriptionPadding.Bottom / 2);
            descriptionController = new CollapsibleDescriptionController(gcDescription);
        }
        readonly CollapsibleDescriptionController descriptionController;
        const string RateLimitNote = "AI services used for this demo have been rate limited. As such, you may experience performance-related delays when exploring the capabilities of DevExpress AI-powered Extensions. When connected to your own AI model/service without rate limits, DevExpress AI-powered Extensions will perform seamlessly, without artificial delays.";

        protected override void OnShown(EventArgs e) {
            base.OnShown(e);
            Ribbon.ShowMessage(CreateRibbonMessage(RateLimitNote, "svgimages/icon%20builder/actions_info.svg", System.Windows.Forms.MessageBoxIcon.Warning));
        }
        internal static XtraBars.Ribbon.RibbonMessageArgs CreateRibbonMessage(string text, string image, System.Windows.Forms.MessageBoxIcon icon) {
            var message = new XtraBars.Ribbon.RibbonMessageArgs();
            message.Text = text;
            message.Icon = icon;
            message.ImageOptions.SvgImage = Images.ImageResourceCache.Default.GetSvgImage(image);
            message.ImageOptions.SvgImageSize = new Size(24, 24);
            return message;
        }
        protected override void SetFormParam() {
            Icon = Utils.ResourceImageHelper.CreateIconFromResourcesEx("DevExpress.AI.Demos.AppIcon.ico", typeof(frmMain).Assembly);
        }   
        protected override string ProductName {
            get { return "AI"; }
        }
        protected override string DemoName {
            get { return "WinForms AI-powered Extensions"; }
        }
        protected override bool SupportAdvancedTitlePainting {
            get { return false; }
        }
#if NET
        protected override DXperience.Demos.RibbonMenuManager CreateRibbonMenuManager() {
            return new AIRibbonMenuManager(this);
        }
#endif
        protected override void ShowModule(string name, XtraEditors.GroupControl group, LookAndFeel.DefaultLookAndFeel lookAndFeel) {
            DemosInfo.ShowModule(name, group, RibbonMenuManager);
            descriptionController.ShowModule(group, base.AllowDescriptionText ? DXperience.Demos.ModulesInfo.Instance.CurrentModuleBase.Description : null);
        }
        protected override bool AllowDescriptionText {
            get { return false; }
        }

        protected override void FillNavBar() {
            DXperience.Demos.ModulesInfo.FillAccordionControl(accordionControl1, XtraNavBar.NavBarGroupStyle.SmallIconsList, true, XtraNavBar.NavBarImage.Large);
        }
        protected override bool CanUseEmptyRootPadding(string name) {
            return true;
        }
        protected override void ShowAbout() {
            BaseEdit.About();
        }
#if !NET
        protected override void RegisterDemos() {
            DXperience.Demos.MainFormRegisterDemoHelper.RegisterDemos(
                x => x.Group != DemoData.Model.Repository.WinAIChatControlGroupName);
        }
#endif
    }
}
