using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width;

    public int height;

    public Tile GrassTile;
    public Tile MountainTile;

    public Transform cam; //just to transform the main cameras location. 

    private void Start()
    {
        GenerateGrid();
        //was wondering why it wasn't spawning the board(was because I didn't have anything to call on GenerateGrid())
    }
    void GenerateGrid()
    {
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
            }
        }
        cam.transform.position = new Vector3(width/2f - 0.5f, height/2f - 0.5f, -10);
        //This one's in charge of just centering the camera, sure I could also manually move the tiles/board to fit the camera but then the coordinates of each tile would be a wonky number. By moving the cam instead, we can keep (0,0) as the starting point.
    }
}
