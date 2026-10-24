using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RecipeData
{
    public string recipeID;
    public string recipeName;

    public int points;

    public List<RecipeStep> steps;

    public bool IsCompleted()
    {
        foreach (RecipeStep step in steps)
        {
            if (!step.completed)
                return false;
        }

        return true;
    }
}