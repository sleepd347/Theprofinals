using UnityEngine;

public class BasicAttack : MonoBehaviour
{
	public static Instance BasicAttack;

	private void Awake()
	{
		Instance = this;
	}
	// if click on attack button, track mouse button and mark the tiles its on,to the left/right, up or down as "Attackable Tiles"? Gotta make a new function for Attackable tiles then to make it so that if enemy on attackable tile ON mouse down, destroy?
	private void OnMouseEnter()
	{
		centerTile = new Vector2 current.mouse.position;
		NoncenterTile = centerTile + 
	}
}
