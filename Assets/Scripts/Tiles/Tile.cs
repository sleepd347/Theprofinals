using Unity.VisualScripting;
using UnityEngine;

public abstract class Tile: MonoBehaviour
{
    [SerializeField] protected SpriteRenderer Renderer; //'protected' allows the derived tiles and scripts to also access the Renderer function instead of making multiple instances of it.
    //The SerializeField makes it so that the Unity inspector will actually have it? Without SerializeField, only things set to public will show up. 

    [SerializeField] private GameObject highlight;

    [SerializeField] private bool isWalkable;

    public string Tilename;

    public BaseUnit OccupiedUnit; //Tracks which specific unit is actually on the tile if there is one, if nobody is on the tile its set to null.
    public bool Walkable => isWalkable && OccupiedUnit == null; //you can move to the tile if it is listed as a isWalkable tile and there is no units on it currently(OccupiedUnit == null).
    public virtual void Init(int x, int y) //by using 'virtual' I make it so that while this functions till runs on all the tiles, individual tiles can override it?
        //In this case, the mountain tiles don't need that checkerboard pattern?
    {

    }
    private void OnMouseEnter()
    {
        highlight.SetActive(true);
        //I'm not too sure on what this does? I'm pretty sure it's just tracking whether our mouse hits each tiles collider, and if it does the highlight appears.
        MenuManager.instance.ShowTileInfo(this);
    }

    private void OnMouseExit()
    {
        highlight.SetActive(false);
        //I'm assuming this one is then if no mouse is on tile, it turns off the highlight. Lest we want the highlight to be on for every tile always.
        MenuManager.instance.ShowTileInfo(null);
    }
    private void OnMouseDown()
    {
        if(GameManager.instance.GameState != GameState.HeroesTurn)
        {
            return;
        }
        if (OccupiedUnit != null)
        {
            if (OccupiedUnit.Faction == Faction.Hero) UnitManager.Instance.Setselectedhero((BaseHero)OccupiedUnit); //Basically if you click on a unit and its from the Hero faction, return that to the Setselectedhero in MenuManager.
            else
            {
                if (UnitManager.Instance.selectedhero != null)
                {
                    var enemy = (BaseEnemy)OccupiedUnit;
                    Destroy (enemy.gameObject);
                    UnitManager.Instance.Setselectedhero(null);
                }
            }
        }
        else
        {
            if (UnitManager.Instance.selectedhero != null && Walkable)
            {
                SetUnit(UnitManager.Instance.selectedhero);
                UnitManager.Instance.Setselectedhero(null) ;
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