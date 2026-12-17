using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Controls;
using System.Collections.Generic;
using System.Linq;

namespace DevExpress.ApplicationUI.Demos {
    public partial class AlertControlProperties : XtraUserControl {
        AlertControl aControl;
        PopupMenu menu;
        public event EventHandler AllowHtmlTextChanged;
        bool initValues = false;
        bool shouldSwitchAnimationList = false;
        List<ImageComboBoxItem> filteredAnimations = new List<ImageComboBoxItem>();
        readonly AlertFormLocation[] centerOptions = { AlertFormLocation.TopCenter, AlertFormLocation.BottomCenter, AlertFormLocation.Center };
        readonly AlertFormShowingEffect[] horizontalAnimations = { AlertFormShowingEffect.MoveHorizontal, AlertFormShowingEffect.SlideHorizontal };
        public AlertControlProperties() {
            InitializeComponent();
            InitProperties();
        }

        void InitProperties() {
            icbControlBoxPosition.Properties.Items.AddEnum(typeof(AlertFormControlBoxPosition));
            icbFormDisplaySpeed.Properties.Items.AddEnum(typeof(AlertFormDisplaySpeed));
            icbFormLocation.Properties.Items.AddEnum(typeof(AlertFormLocation));
            icbShowAnimationType.Properties.Items.AddEnum(typeof(AlertFormShowingEffect));
            icbHideAnimationType.Properties.Items.AddEnum(typeof(AlertFormShowingEffect));

            filteredAnimations.AddRange(
                icbShowAnimationType.Properties.Items
                    .Where(x => !horizontalAnimations.Contains((AlertFormShowingEffect)x.Value)));
        }
        public void InitValues(AlertControl control) {
            initValues = true;
            this.aControl = control;
            this.menu = control.PopupMenu;
            seAutoFormDelay.EditValue = aControl.AutoFormDelay;
            icbControlBoxPosition.EditValue = aControl.ControlBoxPosition;
            icbFormDisplaySpeed.EditValue = aControl.FormDisplaySpeed;
            icbFormLocation.EditValue = aControl.FormLocation;
            icbShowAnimationType.EditValue = aControl.ShowAnimationType;
            icbHideAnimationType.EditValue = aControl.HideAnimationType;
            ceAllowHtmlText.Checked = aControl.AllowHtmlText;
            ceShowCloseButton.Checked = aControl.ShowCloseButton;
            ceShowPinButton.Checked = aControl.ShowPinButton;
            ceShowTooltips.Checked = aControl.ShowToolTips;
            ceShowPopupMenu.Checked = menu != null;
            ceAutoHeight.Checked = aControl.AutoHeight;
            seFormMaxCount.Value = aControl.FormMaxCount;
            foreach(AlertButton btn in aControl.Buttons) {
                ccbeButtons.Properties.Items.Add(btn.Name, btn.Name, btn.Visible ? CheckState.Checked : CheckState.Unchecked, true);
            }
            initValues = false;
            RaiseAllowHtmlTextChanged();
        }

        private void UpdateAvailableAnimationTypes(bool isCenter) {
            if(shouldSwitchAnimationList) {
                icbShowAnimationType.Properties.Items.Clear();
                icbHideAnimationType.Properties.Items.Clear();

                if(isCenter) {
                    icbShowAnimationType.Properties.Items.AddRange(filteredAnimations);
                    icbHideAnimationType.Properties.Items.AddRange(filteredAnimations);
                }
                else {
                    icbShowAnimationType.Properties.Items.AddEnum(typeof(AlertFormShowingEffect));
                    icbHideAnimationType.Properties.Items.AddEnum(typeof(AlertFormShowingEffect));
                }

                icbHideAnimationType.SelectedIndex = 0;
                icbShowAnimationType.SelectedIndex = 0;
            }
        }

        //<seAutoFormDelay>
        private void seAutoFormDelay_EditValueChanged(object sender, EventArgs e) {
            if(initValues || aControl == null) return;
            aControl.AutoFormDelay = Convert.ToInt32(seAutoFormDelay.Value);
        }
        //</seAutoFormDelay>

        //<icbControlBoxPosition>
        private void icbControlBoxPosition_SelectedIndexChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.ControlBoxPosition = (AlertFormControlBoxPosition)icbControlBoxPosition.EditValue;
        }
        //</icbControlBoxPosition>

        //<icbFormDisplaySpeed>
        private void icbFormDisplaySpeed_SelectedIndexChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.FormDisplaySpeed = (AlertFormDisplaySpeed)icbFormDisplaySpeed.EditValue;
        }
        //</icbFormDisplaySpeed>

        //<icbFormLocation>
        private void icbFormLocation_SelectedIndexChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.FormLocation = (AlertFormLocation)icbFormLocation.EditValue;

            shouldSwitchAnimationList =
                centerOptions.Contains((AlertFormLocation)icbFormLocation.OldEditValue) ^
                centerOptions.Contains((AlertFormLocation)icbFormLocation.EditValue);
            UpdateAvailableAnimationTypes(centerOptions.Contains((AlertFormLocation)icbFormLocation.EditValue));
        }
        //</icbFormLocation>

        //<ceAllowHtmlText>
        private void ceAllowHtmlText_CheckedChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.AllowHtmlText = ceAllowHtmlText.Checked;
            RaiseAllowHtmlTextChanged();
        }
        //</ceAllowHtmlText>

        void RaiseAllowHtmlTextChanged() {
            if(AllowHtmlTextChanged != null) AllowHtmlTextChanged(this, EventArgs.Empty);
        }

        //<ceShowCloseButton>
        private void ceShowCloseButton_CheckedChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.ShowCloseButton = ceShowCloseButton.Checked;
        }
        //</ceShowCloseButton>

        //<ceShowPinButton>
        private void ceShowPinButton_CheckedChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.ShowPinButton = ceShowPinButton.Checked;
        }
        //</ceShowPinButton>

        //<ceShowPopupMenu>
        private void ceShowPopupMenu_CheckedChanged(object sender, EventArgs e) {
            if(initValues) return;
            if(ceShowPopupMenu.Checked)
                aControl.PopupMenu = menu;
            else aControl.PopupMenu = null;
        }
        //</ceShowPopupMenu>

        //<ceShowTooltips>
        private void ceShowTooltips_CheckedChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.ShowToolTips = ceShowTooltips.Checked;
        }
        //</ceShowTooltips>

        //<ccbeButtons>
        private void ccbeButtons_EditValueChanged(object sender, EventArgs e) {
            if(initValues || aControl == null) return;
            foreach(AlertButton btn in aControl.Buttons) 
                btn.Visible = ccbeButtons.Text.IndexOf(btn.Name) >= 0;    
        }
        //</ccbeButtons>
        private void ceAutoHeight_CheckedChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.AutoHeight = ceAutoHeight.Checked;
        }
        private void seFormMaxCount_EditValueChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.FormMaxCount = (int)seFormMaxCount.Value;
        }
        public bool AutoCloseFormOnClick { get { return ceAutoClose.Checked; } }
        private void icbHideAnimationType_EditValueChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.HideAnimationType = (AlertFormShowingEffect)icbHideAnimationType.EditValue;
        }
        private void icbShowAnimationType_EditValueChanged(object sender, EventArgs e) {
            if(initValues) return;
            aControl.ShowAnimationType = (AlertFormShowingEffect)icbShowAnimationType.EditValue;
        }
    }
}
