// Program.cs
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using OpenAI;

namespace AgentThreadPersistenceDemo
{
    internal class Program
    {
        private static async Task Main()
        {
            // 1) Create agent
            AIAgent agent = new AzureOpenAIClient(
                    new Uri("https://myaiserviceluiscoco.openai.azure.com"),
                    new AzureCliCredential())
                .GetChatClient("gpt-4o-mini")
                .CreateAIAgent(instructions: "You are a helpful assistant.", name: "Assistant");

            // 2) Start a new conversation thread and add one exchange
            AgentThread thread = agent.GetNewThread();
            Console.WriteLine(await agent.RunAsync("Tell me a short pirate joke.", thread));

            // 3) Serialize thread state to JSON and persist (e.g., file/DB/blob)
            JsonElement serializedThread = thread.Serialize();
            string serializedJson = JsonSerializer.Serialize(serializedThread, JsonSerializerOptions.Web);

            string filePath = Path.Combine(Path.GetTempPath(), "agent_thread.json");
            await File.WriteAllTextAsync(filePath, serializedJson);
            Console.WriteLine($"\nThread saved to: {filePath}");

            // 4) Load JSON from storage and deserialize back to an AgentThread
            string loadedJson = await File.ReadAllTextAsync(filePath);
            JsonElement reloaded = JsonSerializer.Deserialize<JsonElement>(loadedJson)!;

            AgentThread resumedThread = agent.DeserializeThread(reloaded);

            // 5) Continue the conversation using the resumed thread
            Console.WriteLine(await agent.RunAsync("Now tell that joke in the voice of a pirate.", resumedThread));
        }
    }
}
