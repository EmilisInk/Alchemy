using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecipeManager : MonoBehaviour
{
    public static RecipeManager instance;
    
    public List<Recipe> recipes;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public ElementData GetResult(ElementData a, ElementData b)
    {
        foreach (var recipe in recipes)
        {
            if ((recipe.elementA == a && recipe.elementB == b) ||
                (recipe.elementA == b && recipe.elementB == a))
            {
                return recipe.result;
            }
        }
        
        return null;
    }
}
