using Meal.AI.Agents;

Console.WriteLine("Write \"exit\" for exit application\n");

var agent = new RecipeGeneratorAgent();

while (true)
{
    Console.Write("You: ");
    string? userInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userInput) || userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    try
    {
        var agentResponse = await agent.RunAgentAsync(userInput);
        Console.WriteLine($"Agent: {agentResponse}\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Agent failed: {ex.Message}\n");
    }
}

Console.WriteLine("Exiting...");