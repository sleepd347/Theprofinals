using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public static MenuManager instance;
    [SerializeField] private GameObject selectedheroObject, tileobject, tileunitobject;

    private void Awake()
    {
        instance = this;
    }

    public void ShowTileInfo(Tile tile)
    {
        if (tile == null) //checks whether our mouse is actually hovering over a tile.
        {
            tileobject.SetActive(false);
            tileunitobject.SetActive(false);
            //the tileobject and tileunitobject "scree"(the image plus textmesh) will turn off IF tile == null, aka our mouse isn't hovering over any tiles.
            return;
        }

        tileobject.GetComponentInChildren<TextMeshProUGUI>().text = tile.Tilename; //Stores and copies whatever is written in the game objects Tilename slot. Ex. I've got Grass in the Tilename for the Grass tiles so it updates the tileinfo to say Grass.
        tileobject.SetActive(true); //Actually displays the info, makes it so that they aren't hidden anymore.
        
        if(tile.OccupiedUnit)//Checks whether OccupiedUnit is true for the tile, so whether or not theres a unit on it.
        {
            tileunitobject.GetComponentInChildren<TextMeshProUGUI>().text = tile.OccupiedUnit.UnitName; //Looks at what the unit's tilename says and sets the tile unit info textmesh to that name.
            tileunitobject.SetActive(true); //just sets it active so we can see it.
        }
    }

    public void ShowSelectedHero(BaseHero hero)
    {
        if (hero == null)
        {
            selectedheroObject.SetActive(false); 
            return;
        }
        selectedheroObject.GetComponentInChildren<TextMeshProUGUI>().text = hero.UnitName;
        selectedheroObject.SetActive(true);
    }

}
