Imports System
Imports System.ComponentModel
Imports System.Drawing

#If NET
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.WinForms.Chat;
using DevExpress.Skins;
using DevExpress.XtraDataLayout;
using Microsoft.AspNetCore.Components;
#End If
Namespace DevExpress.AI.Demos

    Public MustInherit Partial Class AgentModuleBase
        Inherits AITutorialControl

#If NET
        BindingSource optionsBindingSource;

        public AgentModuleBase() {
            InitializeComponent();
            UpdatePanelControlBackColor();

            aiChatControl.ChatResponseProviderServiceKey = ChatClientServiceKey;
            aiChatControl.ContentFormat = ResponseContentFormat.Markdown;
            // The chat turns MarkdownConvert into its message content template, so a module uses one or the other.
            if(MessageContentTemplate != null)
                aiChatControl.SetMessageContentTemplate(MessageContentTemplate);
            else
                aiChatControl.MarkdownConvert += MarkdownConvert;
            if(Icon != null || Title != null || Description != null) {
                aiChatControl.SetEmptyMessageAreaTemplate(builder => {
                    builder.OpenComponent<EmptyMessageAreaTemplate>(0);
                    builder.AddAttribute(1, "Icon", Icon);
                    builder.AddAttribute(2, "Title", Title);
                    builder.AddAttribute(3, "Description", Description);
                    builder.CloseComponent();
                });
            }
            aiChatControl.SetPromptSuggestions(PromptSuggestions);
            if(!string.IsNullOrEmpty(Note)) {
                noteLabelControl.Text = Note;
                noteLabelControl.Visible = true;
            }
            InitializeOptions();
        }

        protected override AIChatControl ChatControl => aiChatControl;

        protected abstract string ChatClientServiceKey { get; }
        protected abstract PromptSuggestion[] PromptSuggestions { get; }
        protected abstract string Icon { get; }
        protected abstract string Title { get; }
        protected virtual string Description => null;
        protected virtual string Note => null;
        protected virtual RenderFragment<BlazorChatMessage> MessageContentTemplate => null;

        protected virtual Type GetOptionsType() => null;
        protected AgentModuleOptionsBase Options { get; private set; }
        protected virtual void OnOptionsFieldRetrieved(FieldRetrievedEventArgs e) { }
        protected virtual void OptionsPropertyChanged(object sender, PropertyChangedEventArgs e) { }

        void InitializeOptions() {
            Type optionsType = GetOptionsType();
            if(optionsType == null)
                return;
            optionsBindingSource = new BindingSource();
            optionsBindingSource.DataSource = optionsType;
            Options = (AgentModuleOptionsBase)optionsBindingSource.AddNew();
            Options.PropertyChanged += OptionsPropertyChanged;

            optionsDataLayoutControl.DataSource = optionsBindingSource;
            optionsDataLayoutControl.FieldRetrieved += (s, e) => OnOptionsFieldRetrieved(e);
            optionsDataLayoutControl.RetrieveFields(new RetrieveFieldsParameters() { DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged });
            optionsSidePanel.Visible = true;
        }

        protected override void OnLookAndFeelChanged() {
            base.OnLookAndFeelChanged();
            UpdatePanelControlBackColor();
        }
        void UpdatePanelControlBackColor() {
            panelControl1.BackColor = CommonSkins.GetSkin(LookAndFeel).TranslateColor(SystemColors.Window);
        }
        void MarkdownConvert(object sender, AIIntegration.Blazor.Chat.WebView.AIChatControlMarkdownConvertEventArgs e) {
            string html = MarkdownRenderHelper.ToHtml(e.MarkdownText);
            e.HtmlText = (MarkupString)html;
        }
#End If
    End Class

    Public MustInherit Class AgentModuleOptionsBase
        Implements INotifyPropertyChanged

        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

        Protected Sub NotifyPropertyChanged(<Runtime.CompilerServices.CallerMemberName> ByVal Optional propertyName As String = "")
            RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
        End Sub
    End Class
End Namespace
