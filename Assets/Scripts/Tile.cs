using UnityEngine;

public class Tile: MonoBehaviour
{
    public Color Basecolor;

    public Color Offsetcolor;

    public SpriteRenderer Renderer;

    public GameObject highlight;
    public void Init(bool isOffset)
    {
        if (isOffset == true)
        {
            Renderer.color = Offsetcolor;
            //just turns all the tiles with a odd and even x and y value into the other color.
        }
        else
        {
            Renderer.color = Basecolor;
            //turn the tiles with both even/odd y and x values into the normal color.
        }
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