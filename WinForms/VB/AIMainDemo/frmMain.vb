Imports DevExpress.LookAndFeel
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid
Imports DevExpress.XtraTreeList
Imports System
Imports System.Drawing

Namespace DevExpress.AI.Demos

    Public Partial Class frmMain
        Inherits DXperience.Demos.RibbonMainForm

        Public Sub New()
            MyBase.New()
            Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(GetType(GridControl).TypeHandle)
            Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(GetType(TreeList).TypeHandle)
            Dim descriptionPadding = gcDescription.Padding
            gcDescription.Padding = New Windows.Forms.Padding(descriptionPadding.Left, descriptionPadding.Top \ 2, descriptionPadding.Right, descriptionPadding.Bottom \ 2)
            descriptionController = New CollapsibleDescriptionController(gcDescription)
        End Sub

        Private ReadOnly descriptionController As CollapsibleDescriptionController

        Const RateLimitNote As String = "AI services used for this demo have been rate limited. As such, you may experience performance-related delays when exploring the capabilities of DevExpress AI-powered Extensions. When connected to your own AI model/service without rate limits, DevExpress AI-powered Extensions will perform seamlessly, without artificial delays."

        Protected Overrides Sub OnShown(ByVal e As EventArgs)
            MyBase.OnShown(e)
            Ribbon.ShowMessage(CreateRibbonMessage(RateLimitNote, "svgimages/icon%20builder/actions_info.svg", Windows.Forms.MessageBoxIcon.Warning))
        End Sub

        Friend Shared Function CreateRibbonMessage(ByVal text As String, ByVal image As String, ByVal icon As Windows.Forms.MessageBoxIcon) As XtraBars.Ribbon.RibbonMessageArgs
            Dim message = New XtraBars.Ribbon.RibbonMessageArgs()
            message.Text = text
            message.Icon = icon
            message.ImageOptions.SvgImage = Images.ImageResourceCache.Default.GetSvgImage(image)
            message.ImageOptions.SvgImageSize = New Size(24, 24)
            Return message
        End Function

        Protected Overrides Sub SetFormParam()
            Icon = Utils.ResourceImageHelperCore.CreateIconFromResourcesEx("DevExpress.AI.Demos.AppIcon.ico", GetType(frmMain).Assembly)
        End Sub

        Protected Overrides ReadOnly Property ProductName As String
            Get
                Return "AI"
            End Get
        End Property

        Protected Overrides ReadOnly Property DemoName As String
            Get
                Return "WinForms AI-powered Extensions"
            End Get
        End Property

        Protected Overrides ReadOnly Property SupportAdvancedTitlePainting As Boolean
            Get
                Return False
            End Get
        End Property

#If NET
        protected override DXperience.Demos.RibbonMenuManager CreateRibbonMenuManager() {
            return new AIRibbonMenuManager(this);
        }
#End If
        Protected Overrides Sub ShowModule(ByVal name As String, ByVal group As GroupControl, ByVal lookAndFeel As DefaultLookAndFeel)
            DemosInfo.ShowModule(name, group, RibbonMenuManager)
            descriptionController.ShowModule(group, If(MyBase.AllowDescriptionText, DXperience.Demos.ModulesInfo.Instance.CurrentModuleBase.Description, Nothing))
        End Sub

        Protected Overrides ReadOnly Property AllowDescriptionText As Boolean
            Get
                Return False
            End Get
        End Property

        Protected Overrides Sub FillNavBar()
            DXperience.Demos.ModulesInfo.FillAccordionControl(accordionControl1, XtraNavBar.NavBarGroupStyle.SmallIconsList, True, XtraNavBar.NavBarImage.Large)
        End Sub

        Protected Overrides Function CanUseEmptyRootPadding(ByVal name As String) As Boolean
            Return True
        End Function

        Protected Overrides Sub ShowAbout()
            Call BaseEdit.About()
        End Sub

#If Not NET
        Protected Overrides Sub RegisterDemos()
            DXperience.Demos.MainFormRegisterDemoHelper.RegisterDemos(Function(x) Not Equals(x.Group, DemoData.Model.Repository.WinAIChatControlGroupName))
        End Sub
#End If
    End Class
End Namespace
