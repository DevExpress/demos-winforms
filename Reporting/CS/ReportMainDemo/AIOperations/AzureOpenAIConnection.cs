using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using DevExpress.Data.Utils;
using OpenAI;

namespace DevExpress.AI.Demos {
    static class AzureOpenAIConnection {
        public const string EndpointVariableName = "AZURE_OPENAI_ENDPOINT";
        public const string ApiKeyVariableName = "AZURE_OPENAI_API_KEY";
        const string V1Path = "/openai/v1";
        static string Endpoint {
            get {
                string url = GetEnvironmentValueOrDefault(EndpointVariableName, "https://api.devexpress.com/demo-openai").TrimEnd('/');
                if(url.EndsWith(V1Path, StringComparison.OrdinalIgnoreCase))
                    url = url.Substring(0, url.Length - V1Path.Length);
                return url;
            }
        }
        static string ApiKey {
            get { return GetEnvironmentValueOrDefault(ApiKeyVariableName, "DEMO"); }
        }
        public static OpenAIClient CreateClient(PipelineTransport transport, PipelinePolicy retryPolicy = null) {
            return new OpenAIClient(new ApiKeyCredential(ApiKey), new OpenAIClientOptions() {
                Endpoint = new Uri(Endpoint + V1Path),
                Transport = transport,
                RetryPolicy = retryPolicy
            });
        }
        public static void ExportToProcessEnvironment() {
            SafeEnvironment.SetEnvironmentVariable(EndpointVariableName, Endpoint, EnvironmentVariableTarget.Process);
            SafeEnvironment.SetEnvironmentVariable(ApiKeyVariableName, ApiKey, EnvironmentVariableTarget.Process);
        }
        static string GetEnvironmentValueOrDefault(string variableName, string defaultValue) {
            string value = SafeEnvironment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.User);
            return string.IsNullOrEmpty(value) ? defaultValue : value;
        }
    }
}
