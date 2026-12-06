using System.Collections.Generic;
using System.Linq;
using UnityEditor.Tilemaps;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width;

    public int height;

    public Tile GrassTile;
    public Tile MountainTile;

    public Transform cam; //just to transform the main cameras location. 

    private Dictionary<Vector2, Tile> tiles; 
    //Declares a new class where I can store tiles. *So Dictionary assings a "key" to each of its individual data(I thinks?) which allows for easy lookup/grabbing certain data. In this case, my key is the (x,y) coordinates. I ask for the tile at (5,3) and it gives me the tile at (5,3). I think that's how it works.

    public static GridManager Instance;

    private void Awake()
    {
        Instance = this; //just easy way to make it so that other scripts(namely GameManager) can reference Gridmanager.
    }
    public void GenerateGrid()
    {
        tiles = new Dictionary<Vector2, Tile>(); //this is when we actually build the tiles dictionary. So far, it's just been declared as a thing, but now we actually build the dictionary called tiles.
        for (int x = 0; x < width; x++) //For each x less than the width, repeat that many times.
        {
            for (int y = 0; y < height; y++) //combined with the x<width function, this gives us a total of width x height amount of positions/coordinates.
            {
                Tile randomtile = Random.Range(0, 6) == 3 ? MountainTile : GrassTile; //new variable, and if the random number chosen is 3, we set that tile to a mountian tile, otherwise it's a grass tile?
                var SpawnedTile = Instantiate(randomtile, new Vector3(x, y), Quaternion.identity);  //replaced the tile prefab with the randomtile variable, so now whenever it spawns a tile, it should have a chance of being a "mountain tile" that gets spawned.
                //Tile spawner, for each (x,y) position.
                SpawnedTile.name = $"Tile{x}{y}"; 
                //Names each of the spawned tiles according to their x and y position for easy tracking.
                var isOffset = (x%2 == 0 && y%2 != 0) || (x%2 != 0 && y%2 == 0);
                //This is to keep track of alternating tiles? % returns ONLY the remainder(it does NOT mean the same as /2) and we specify %2 because anything divisible by 2 with no remainder is a even number.
                //If the remainder = 0, its even, if we get a remainder of 1, its' odd.
                //isOffset returns true for when SPECIFICALLY either x or y is odd and the other variable is even. If both x and y is odd/even, it returns false.
                SpawnedTile.Init(x,y);

                tiles[new Vector2(x, y)] = SpawnedTile; //This throws all of the spawned tiles into the the tiles dictionary with their actual x and y positions recorded.
            }
        }
        cam.transform.position = new Vector3(width/2f - 0.5f, height/2f - 0.5f, -10);
        //This one's in charge of just centering the camera, sure I could also manually move the tiles/board to fit the camera but then the coordinates of each tile would be a wonky number. By moving the cam instead, we can keep (0,0) as the starting point.
        GameManager.instance.ChangeState(GameState.SpawnHeroes);
    }

    public Tile GetHeroSpawnTile()
    {
        return tiles.Where(t => t.Key.x < width / 2 && t.Value.Walkable).OrderBy(t => Random.value).First().Value;
        //so this finds all the tiles where the x is less than half the width, take the walkable ones, and then assigns a random value to those tiles and returns whicher tile is first/lowest?
        //the (t=>t.Key.x) part means it goes through all the entries we have in our tiles dictionary? So we filter out all the tiles where x < width/2, then we check if their marked as Walkable, and we take that final batch and shuffle.
    }
    public Tile GetEnemySpawnTile()
    {
        return tiles.Where(t => t.Key.x > width / 2 && t.Value.Walkable).OrderBy(t => Random.value).First().Value;
    }
    public Tile GetTileAtPosition(Vector2 position) //takes (x,y) position and returns the tile at that location.
    {
        if (tiles.TryGetValue(position, out var tile)) //Ok this checks the Tile dictionary for if we have a tile at the position we got from Hero1.
        {
            return tile; //pulls out the actual tile(not just coords) from the dictionary at that coordinate and sends it back to Hero1.
        }
        return null;
    }
    public Tile ResetTiles(bool Moved = false)
    {
        if(Moved == true)
        {
            foreach (var tile in tiles.Values)
            {
                tile.CanMoveHere = false; //resets all the tiles to not be able to move to them.
            }
        }
        return null;
    }
}
