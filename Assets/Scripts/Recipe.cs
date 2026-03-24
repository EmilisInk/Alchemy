using UnityEngine;

[CreateAssetMenu(fileName = "Recipe", menuName = "ScriptableObjects/Recipe")]
public class Recipe : ScriptableObject
{
    public ElementData elementA;
    public ElementData elementB;
    public ElementData result;
}
