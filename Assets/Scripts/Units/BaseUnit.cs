using UnityEngine;

public class BaseUnit : MonoBehaviour
    //The BaseEnemy and BaseHero derives from BaseUnit. Then Hero1 and Enemy1 will derive from BaseEnemy and BaseHero. BaseUnit is for like universal behavior we want every unit to have.
    //BaseUnit -> BaseHero/BaseEnemy -> Hero()/Enemy()
{
    public Tile OccupiedTile;
    public Faction Faction;
    public string UnitName;

}
