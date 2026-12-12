using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class BasicAttack : MonoBehaviour
{
    public bool isAttacking = false;
    public static BasicAttack Instance;
    public Tile HoveringOverthis;

    private void Awake()
    {
        Instance = this;
    }
    public void Attack()
    {
        isAttacking = !isAttacking;
    }
    Vector2[] Attackpositions =
    {
        new Vector2(0,0),
        new Vector2(1,0),
        new Vector2(-1,0),
        new Vector2(0,1),
        new Vector2(0,-1)
    };
    public void AttackCheck()
    {
        foreach (var attack in Attackpositions)
        {
            Vector2 centertile = HoveringOverthis.transform.position;
            Vector2 attacktiles = centertile + attack;
            Tile attacking = GridManager.Instance.GetTileAtPosition(attacktiles);
            attacking.attackHighlight.SetActive(true);
        }

    }
}