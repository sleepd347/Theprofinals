using UnityEngine;

public abstract class Tile: MonoBehaviour
{
    [SerializeField] protected SpriteRenderer Renderer; //'protected' allows the derived tiles and scripts to also access the Renderer function instead of making multiple instances of it.
    //The SerializeField makes it so that the Unity inspector will actually have it? Without SerializeField, only things set to public will show up. 

    private GameObject highlight;
    public virtual void Init(int x, int y) //by using 'virtual' I make it so that while this functions till runs on all the tiles, individual tiles can override it?
        //In this case, the mountain tiles don't need that checkerboard pattern?
    {

    }
    private void OnMouseEnter()
    {
        highlight.SetActive(true);
        //I'm not too sure on what this does? I'm pretty sure it's just tracking whether our mouse hits each tiles collider, and if it does the highlight appears.
    }

    private void OnMouseExit()
    {
        highlight.SetActive(false);
        //I'm assuming this one is then if no mouse is on tile, it turns off the highlight. Lest we want the highlight to be on for every tile always.
    }
}