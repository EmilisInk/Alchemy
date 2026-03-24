using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Element", menuName = "ScriptableObjects/ElementData")]
public class ElementData : ScriptableObject
{
    public string elementName;
    public Sprite icon;
}
