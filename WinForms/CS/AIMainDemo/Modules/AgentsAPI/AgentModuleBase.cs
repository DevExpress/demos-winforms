using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
#if NET
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.WinForms.Chat;
using DevExpress.Skins;
using DevExpress.XtraDataLayout;
using Microsoft.AspNetCore.Components;
#endif
namespace DevExpress.AI.Demos {
    public abstract partial class AgentModuleBase : AITutorialControl {
#if NET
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
#endif
    }
    public abstract class AgentModuleOptionsBase : INotifyPropertyChanged {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] String propertyName = "") {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
