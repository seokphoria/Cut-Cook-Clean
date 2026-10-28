using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RecipeStep
{
    public string stepID;

    [TextArea]
    public string description;

    public bool completed;

    [Header("Pot Requirements")]
    public bool requiresWater;
    public List<PotIngredientRequirement> requiredIngredients;
    public float requiredCookTime;

    [Header("Bowl Requirements")]
    public bool usesBowl;
    public bool requiresBowlWater;
    public List<PotIngredientRequirement> requiredBowlIngredients;
    public int requiredKneads;

    [Header("Scoring")]
    public int maxPoints = 100;

    [Tooltip(
        "Time in seconds that earns maximum points."
    )]
    public float targetTime = 5f;

    [Tooltip(
        "Time at which this step reaches minimum points."
    )]
    public float slowTime = 15f;

    [Tooltip(
        "Minimum points awarded for completing the step."
    )]
    public int minimumPoints = 20;

    [HideInInspector]
    public float completionTime;

    [HideInInspector]
    public int pointsAwarded;

    [HideInInspector]
    public float stepDuration;
}

[System.Serializable]
public class PotIngredientRequirement
{
    public string itemID;
    public bool mustBeChopped;
}