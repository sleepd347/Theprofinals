using NUnit.Framework;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class UnitManager : MonoBehaviour
{
    public static UnitManager Instance;

    private List<ScriptableUnits> units;

    public BaseHero selectedhero;

    private void Awake()
    {
        Instance = this;
        units = Resources.LoadAll<ScriptableUnits>("Units").ToList(); //Goes into the Resources folder in Unity, then into the Units folder inside Resources and looks through the subfolders for anything that is a ScriptableUnits.
    }

    public void SpawnHeroes()
    {
        var HeroCount = 1; //how many heroes I want.

        for(int i = 0; i < HeroCount; i++)
        {
            var randomPrefab = GetRandomUnit<BaseHero>(Faction.Hero); //This is the actual part responsible for telling GetRandomUnit we want a unit with the specifications of BaseHero(as the type) and it being in the Hero faction.
            var spawnedHero = Instantiate(randomPrefab); //And NOW we actually spawn the hero we randomly grabbed(not random rn because theres only one option)
            var RandomSpawnTile = GridManager.Instance.GetHeroSpawnTile(); //just grabs the position of the spawn tile from Gridmanager.

            RandomSpawnTile.SetUnit(spawnedHero); //This tracks where the hero is on the tile board?
        }

        GameManager.instance.ChangeState(GameState.SpawnEnemies);
    }
    public void SpawnEnemies()
    {
        var EnemyCount = 1;

        for (int i = 0; i < EnemyCount; i++)
        {
            var randomPrefab = GetRandomUnit<BaseEnemy>(Faction.Enemy); //This is the actual part responsible for telling GetRandomUnit we want a unit with the specifications of BaseHero(as the type) and it being in the Hero faction.
            var spawnedEnemy = Instantiate(randomPrefab); //And NOW we actually spawn the hero we randomly grabbed(not random rn because theres only one option)
            var RandomSpawnTile = GridManager.Instance.GetEnemySpawnTile();

            RandomSpawnTile.SetUnit(spawnedEnemy);
        }

        GameManager.instance.ChangeState(GameState.HeroesTurn); //move on to the actual attacking and movement after spawning everything.
    }

    private T GetRandomUnit<T>(Faction faction) where T : BaseUnit
    {
        return (T)units.Where(u => u.Faction == faction).OrderBy(o => Random.value).First().UnitPrefab; //tf?
        //ok uh so we're going through the "Units" list, looking for all the units with the specified faction, shuffle(?) them around and return the prefab of whichever one ends up being "first"?
        //This is the one responsible for yoinking a random Hero unit from the units list.
    }
    public void Setselectedhero(BaseHero hero)
    {
        selectedhero = hero;
        MenuManager.instance.ShowSelectedHero(hero);
        Hero1.Instance.MoveCheck(true); //Just make it call MoveCheck as well when we run Setselectedhero(which happens when we actually click on a tile with a hero on it.
    }
}
