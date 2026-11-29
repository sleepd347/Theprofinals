using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class GameManager: MonoBehaviour
{
    public static GameManager instance;
    public GameState GameState; //Ok so states are kind of like priorities the game goes through(i think)? Or more so like stages? It goes through this state first, then the next, then the next, and so on?

    private void Awake() //So the Awake function runs before everything else, even start?
    {
        instance = this; //Makes it so that other scripts can easily reference GameManager.cs by using GameManager.Instance and put into the Awake function, that's the first thing that happens when you press play.
    }

    void Start()
    {
        ChangeState(GameState.GenerateGrid); //We set the GameState to be at GenerateGrid when the Start functions runs.
    }

    public void ChangeState(GameState newState)
    {//Ok my understanding of this function is a bit goofy right now and I want to sleep but from what I gather, this function is kind of like the instructions for the game state? Other scripts reference this to know what is the current GameState?
     //Other scripts will reference this and if the current game state(newState) matches their own, then they will run their scripts and before finishing their scripts they will call GameManager to advance to the next state/stage? So like a relay I think?
     //*Granted I'd have to actually first follow the video and implement all those different scripts and call functions first to get a better idea of how it actually works but I'm just too sleepy right now. Do it tmrw.
        GameState = newState;
        switch(newState)
        {
            case GameState.GenerateGrid:
                GridManager.Instance.GenerateGrid();
                break;
            case GameState.SpawnHeroes:
                UnitManager.Instance.SpawnHeroes();
                break;
            case GameState.SpawnEnemies:
                UnitManager.Instance.SpawnEnemies();
                break;
            case GameState.HeroesTurn:
                break;
            case GameState.EnemiesTurn:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newState), newState, null); //ok I dont know what this last part(the throw new argument) of it does right now.
        }
    }
}

public enum GameState //basically makes a list of names and declares a custom definition GameState(like bool, int, var, etc.).
{
    GenerateGrid = 0,
    SpawnHeroes = 1,
    SpawnEnemies = 2,
    HeroesTurn = 3,
    EnemiesTurn = 4,
    //GameState can only store GenerateGrid, SpawnHeroes, SpawnEnemies, HeroesTurn, and EnemiesTurn.
}