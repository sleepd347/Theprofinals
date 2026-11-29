using UnityEngine;

public class GrassTile : Tile
{
    [SerializeField] private Color Basecolor;
    //Apprently without adding SerializeField to BaseColor and Offsetcolor, they straight up disappear from the project.
    [SerializeField] private Color Offsetcolor;

    public override void Init(int x, int y)
    {
        var isOffset = (x+y) % 2 ==1;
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

}
