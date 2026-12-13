
using Homework_Recepies;

List<Recipe> recipes = new List<Recipe>
        {
            new Recipe("Шопска салата", "Салата"),
            new Recipe("Цезар", "Салата"),
            new Recipe("Тирамису", "Десерт"),
            new Recipe("Крем карамел", "Десерт")
        };


Console.WriteLine("Категория: Десерт");
List<Recipe> desserts = FilterByCategory(recipes, "Десерт");
PrintRecipes(desserts);

Console.WriteLine();


Console.WriteLine("Категория: Супа");
List<Recipe> soups = FilterByCategory(recipes, "Супа");
PrintRecipes(soups);

Console.WriteLine();

Console.WriteLine($"Общ брой рецепти в първоначалния списък: {recipes.Count}");
    
    static List<Recipe> FilterByCategory(List<Recipe> recipes, string category)
{
    List<Recipe> result = new List<Recipe>();

    foreach (Recipe recipe in recipes)
    {
        if (recipe.Category == category)
        {
            result.Add(recipe);
        }
    }

    return result;
}

static void PrintRecipes(List<Recipe> filteredRecipes)
{
    if (filteredRecipes.Count == 0)
    {
        Console.WriteLine("Няма рецепти");
    }
    else
    {
        foreach (Recipe recipe in filteredRecipes)
        {
            Console.WriteLine(recipe.Name);
        }
    }
}