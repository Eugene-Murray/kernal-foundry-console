using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using DotNetEnv;

class Program
{
    static async Task Main()
    {
        // Load environment variables from .env file
        Env.Load();

        // Get configuration from environment variables
        var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") 
            ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT environment variable is required");
        var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") 
            ?? throw new InvalidOperationException("AZURE_OPENAI_DEPLOYMENT_NAME environment variable is required");
        var apiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");

        var builder = Kernel.CreateBuilder();

        // Prefer Managed Identity for production environments
        if (!string.IsNullOrEmpty(apiKey))
        {
            builder.AddAzureOpenAIChatCompletion(
                deploymentName: deploymentName,
                endpoint: endpoint,
                apiKey: apiKey);
        }
        else
        {
            // Use Managed Identity (recommended for Azure-hosted applications)
            //builder.AddAzureOpenAIChatCompletion(
            //    deploymentName: deploymentName,
            //    endpoint: endpoint);
            Console.WriteLine("API key is not set. Please set AZURE_OPENAI_API_KEY");
        }

        var kernel = builder.Build();

        Console.WriteLine("Enter your prompt: ");
        var prompt = Console.ReadLine();

        try
        {
            // Fix: Ensure 'prompt' is not null before passing to InvokePromptAsync
            if (string.IsNullOrWhiteSpace(prompt))
            {
                Console.WriteLine("Prompt cannot be empty.");
            }
            else
            {
                var result = await kernel.InvokePromptAsync(prompt);
                Console.WriteLine(result);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.ReadLine();
    }
}