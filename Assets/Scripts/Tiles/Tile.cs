using Unity.VisualScripting;
using UnityEngine;

public abstract class Tile: MonoBehaviour
{
    [SerializeField] protected SpriteRenderer Renderer; //'protected' allows the derived tiles and scripts to also access the Renderer function instead of making multiple instances of it.
    //The SerializeField makes it so that the Unity inspector will actually have it? Without SerializeField, only things set to public will show up. 

    [SerializeField] private GameObject highlight;
    public GameObject attackHighlight;

    [SerializeField] private bool isWalkable;
    public bool isAttackable;
    public static Tile Instance;

    public bool CanMoveHere; //Im thinking just use this as a check for when we click on a tile to see if we can actually move there.

    public string Tilename;
    public bool Attacking = false;
    public BaseUnit OccupiedUnit; //Tracks which specific unit is actually on the tile if there is one, if nobody is on the tile its set to null.
    public bool Walkable => isWalkable && OccupiedUnit == null; //you can move to the tile if it is listed as a isWalkable tile and there is no units on it currently(OccupiedUnit == null).

    public virtual void Awake()
    {
        Instance = this;
    }
    public virtual void Init(int x, int y) //by using 'virtual' I make it so that while this functions till runs on all the tiles, individual tiles can override it?
        //In this case, the mountain tiles don't need that checkerboard pattern?
    {

    }
    private void OnMouseEnter()
    {
        BasicAttack.Instance.HoveringOverthis = this;
        if (BasicAttack.Instance.isAttacking == true)
        {
            BasicAttack.Instance.AttackCheck();
        }
        else
        {
            highlight.SetActive(true);
        }
        //I'm not too sure on what this does? I'm pretty sure it's just tracking whether our mouse hits each tiles collider, and if it does the highlight appears.
        MenuManager.instance.ShowTileInfo(this);
    }
    private void OnMouseExit()
    {
        highlight.SetActive(false);
        //I'm assuming this one is then if no mouse is on tile, it turns off the highlight. Lest we want the highlight to be on for every tile always.
        MenuManager.instance.ShowTileInfo(null);
        attackHighlight.SetActive(false);
    }
    private void OnMouseDown()
    {
        if(GameManager.instance.GameState != GameState.HeroesTurn)
        {
            return;
        }
        if (OccupiedUnit != null) //If you select a tile and there is in fact a unit on it.
        {
            if (OccupiedUnit.Faction == Faction.Hero) {
                UnitManager.Instance.Setselectedhero((BaseHero)OccupiedUnit); 
            } //Basically if you click on a unit and its from the Hero faction, return that to the Setselectedhero in MenuManager.
            else //if the unit isnt a part of the hero faction, aka a enemy.
            {
                if (UnitManager.Instance.selectedhero != null) //it checks if you have selected a hero? again? 
                {
                    var enemy = (BaseEnemy)OccupiedUnit; //set the unit on that tile to BaseEnemy from BaseUnit? Well its specifying/highlighting the fact whatever that unit you clicked on is a BaseEnemy?
                    Destroy(enemy.gameObject); //Destroys/kills the enemy.
                    UnitManager.Instance.Setselectedhero(null); //after you make move, you deselect the hero.
                }
            }
        }
        else
        {
            if (UnitManager.Instance.selectedhero != null && Walkable && CanMoveHere == true) //Checks if you have a hero selected + if the tile you clicked on is walkable. //Also made it so it checks whether you can move to the tile via CanMoveHere.
            {
                SetUnit(UnitManager.Instance.selectedhero); //Calls SetUnit on the hero you selected, so that hero moves to the tile.
                UnitManager.Instance.Setselectedhero(null) ; //Deselects the hero after you make the move, otherwise it would always be set to that hero. 
                Hero1.Instance.MoveCheck( false);//Well should reset CanMoveHere so the tiles we move to aren't permanently accessible.
                GridManager.Instance.ResetTiles(true); //Resets all the tiles to not be able to move to them after you make a move, otherwise it would always be set to that hero.
            }
        }
    }
    public void SetUnit(BaseUnit unit)
    {
        if (unit.OccupiedTile != null) unit.OccupiedTile.OccupiedUnit = null; //checks where the unit was standing previously, and clears the OccupiedUnit tag from that tile when the unit leaves it. Basically it tells the tile nobody is standing on it anymore?
        unit.transform.position = transform.position; //visually moves the unit to the new tile.
        OccupiedUnit = unit; //set the OccupiedUnit slot(?) of the tile it moved to as that unit. So basically the tile knows who is currently on it right now? I think.
        unit.OccupiedTile = this; //This one tells the unit itself what tile it currently is on, so kind of like the opposite of OccupiedUnit = unit;
    }
}