using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "new unit",menuName = "Scriptable Unit")] //lowkey not too sure on what this does? I mean when I go to create a new assest I have a Scriptable Unit option but I don't know what that's good for.
public class ScriptableUnits : ScriptableObject
{
    public Faction Faction; //I think this is basically just a custom tag for the units? Instead of using unitys built in ones.
    public BaseUnit UnitPrefab;
}

public enum Faction
{
    Hero = 0,
    Enemy = 1,
}