using UnityEngine;

public class Hero1 : BaseHero //This is where we deal with individual differences between each unit. Different attacks for example.
{
    public static Hero1 Instance;
    private void Awake()
    {
        Instance = this;
    }
    Vector2[] Movepositions =
   {
        new Vector2(1,2),
        new Vector2(-1,2),
        new Vector2(1,-2),
        new Vector2(-1,-2),
        new Vector2(2,1),
        new Vector2(2,-1),
        new Vector2(-2,1),
        new Vector2(-2,-1)
    }; //Array of the positions I want the hero to be able to move to, relative to its current positon ofc.

    Vector2[] Attackpositions =
    {
        new Vector2(1,0),
        new Vector2(-1,0),
        new Vector2(0,1),
        new Vector2(0,-1)
    }; 

    public void MoveCheck(bool Stillmoving)
    {
        Vector2 currentPosition = OccupiedTile.transform.position; //OccupiedTile.transform.position already gives us the units current tile.
        foreach (var move in Movepositions)
        {
            Vector2 targetPosition = currentPosition + move; //This one does the actual adding of our current position and the x and y values of each possible move.
            Tile targettile = GridManager.Instance.GetTileAtPosition(targetPosition); //Sends the coordinates of the possible moves to GridManager.
            Stillmoving = true;
            if (Stillmoving == true)
            {
                if (targettile != null && targettile.Walkable)
                {
                    targettile.CanMoveHere = true; //If the tile we recieved back from GridManager is not null and is walkable, we set CanMoveHere to true for that tile.
                }
            }
            else if(Stillmoving != true)
            {
                targettile.CanMoveHere = false;
            }
            
        }
    }

}
