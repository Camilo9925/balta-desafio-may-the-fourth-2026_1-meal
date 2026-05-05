namespace Meal.Objects;

public class RecipeGeneratorResponse
{
    public string RecipeName { get; set; } = string.Empty;
    public string PreparationTime { get; set; } = string.Empty;
    public List<string> Ingredients { get; set; } = new List<string>();
    public List<string> Instructions { get; set; } = new List<string>();
    public string Observations { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"\nRecipe Name: {RecipeName}\nPreparation Time: {PreparationTime}\nIngredients: {string.Join(", ", Ingredients)}\nInstructions:\n{string.Join("\n", Instructions)}\nObservations: {Observations}";
    }
}
