using System;
using System.Windows.Forms;
using DevExpress.Data.Utils;
using DevExpress.XtraEditors;

namespace DevExpress.AI.Demos {
    static class AzureOpenAIConnectionInput {
        public static void AskIfMissing() {
            if(!IsDeveloperMode)
                return;
            AskVariable(AzureOpenAIConnection.ApiKeyVariableName);
            AskVariable(AzureOpenAIConnection.EndpointVariableName);
        }
        static bool IsDeveloperMode {
            get { return string.Equals(AssemblyInfo.Version, $"{AssemblyInfo.VersionShort}.0.0", StringComparison.InvariantCultureIgnoreCase); }
        }
        static void AskVariable(string variableName) {
            if(!string.IsNullOrEmpty(SafeEnvironment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.User)))
                return;
            string value = XtraInputBox.Show($"Please enter {variableName} variable.", variableName, string.Empty);
            if(string.IsNullOrEmpty(value))
                Application.Exit();
            SafeEnvironment.SetEnvironmentVariable(variableName, value, EnvironmentVariableTarget.User);
        }
    }
}
