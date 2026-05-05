using Meal.Objects;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.Text.Json;

namespace Meal.Agents
{
    public class RecipeGeneratorAgent
    {
        public string AgentName { get; set; } = "RecipeGeneratorAgent";
        private const string ModelName = "llama3.2";
        private const string UrlOllama = "http://localhost:11434";
        private readonly string InstructionsFilePath = Path.Combine(AppContext.BaseDirectory, "Agents", "Prompts", "RecipeGeneratorAgent.md");
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public async Task<RecipeGeneratorResponse> RunAgentAsync(string userPrompt)
        {
            var defaultResponse = new RecipeGeneratorResponse
            {
                Observations = "No valid response received from AI."
            };

            string instructions = ReadMarkdownFileOrFallback();

            try
            {
                var ollamaClient = new OllamaApiClient(UrlOllama, ModelName);
                AIAgent agent = ollamaClient.AsAIAgent(instructions: instructions);

                var runTask = agent.RunAsync(userPrompt);
                var timeout = Task.Delay(TimeSpan.FromSeconds(15));
                var finished = await Task.WhenAny(runTask, timeout);

                if (finished != runTask)
                {
                    defaultResponse.Observations = "AI call timed out.";
                    return defaultResponse;
                }

                var response = await runTask;
                string raw = response?.ToString() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(raw))
                {
                    defaultResponse.Observations = "AI returned an empty response.";
                    return defaultResponse;
                }

                if (TryDeserialize(raw, out RecipeGeneratorResponse? parsed))
                {
                    if (string.IsNullOrWhiteSpace(parsed?.RecipeName))
                    {
                        parsed!.Observations = (parsed.Observations ?? string.Empty) + " Missing RecipeName.";
                    }
                    return parsed!;
                }

                if (TryExtractJsonObject(raw, out string? jsonPart) && TryDeserialize(jsonPart!, out parsed))
                {
                    return parsed!;
                }

                defaultResponse.Observations = "Unable to parse AI response as JSON.";
                return defaultResponse;
            }
            catch (JsonException jex)
            {
                return new RecipeGeneratorResponse
                {
                    Observations = $"JSON parse error: {jex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new RecipeGeneratorResponse
                {
                    Observations = $"Agent error: {ex.Message}"
                };
            }
        }

        private string ReadMarkdownFileOrFallback()
        {
            try
            {
                if (File.Exists(InstructionsFilePath))
                    return File.ReadAllText(InstructionsFilePath);

                return @"You are a recipe agent. Return STRICT JSON only with the exact fields:
                {
                  ""RecipeName"": ""string"",
                  ""PreparationTime"": ""string"",
                  ""Ingredients"": [""string""],
                  ""Instructions"": [""string""],
                  ""Observations"": ""string""
                }
                Return only the JSON object, nothing else.";
            }
            catch
            {
                return @"You are a recipe agent. Return STRICT JSON only with the exact fields:
                {
                  ""RecipeName"": ""string"",
                  ""PreparationTime"": ""string"",
                  ""Ingredients"": [""string""],
                  ""Instructions"": [""string""],
                  ""Observations"": ""string""
                }
                Return only the JSON object, nothing else.";
            }
        }

        private static bool TryDeserialize(string json, out RecipeGeneratorResponse? result)
        {
            try
            {
                result = JsonSerializer.Deserialize<RecipeGeneratorResponse>(json, JsonOptions);
                return result is not null;
            }
            catch
            {
                result = null;
                return false;
            }
        }

        private static bool TryExtractJsonObject(string text, out string? json)
        {
            json = null;
            int first = text.IndexOf('{');
            int last = text.LastIndexOf('}');
            if (first >= 0 && last > first)
            {
                json = text.Substring(first, last - first + 1);
                return true;
            }
            return false;
        }
    }
}
