using UnityEngine;

[System.Serializable]
public class RecipeStep
{
    public string stepID;

    [TextArea]
    public string description;

    public bool completed;
}