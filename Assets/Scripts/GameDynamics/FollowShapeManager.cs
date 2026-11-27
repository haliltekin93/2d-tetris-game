using UnityEngine;

public class FollowShapeManager : MonoBehaviour
{
    private ShapeManager followShape = null;
    bool hitBottom = false; //Dibe deðdi mi?

    public Color color = new Color(1f, 1f, 1f, .2f);

    public void CreateFollowShape(ShapeManager realShape,BoardManager board) 
    {
        if (!followShape) 
        {
            followShape=Instantiate(realShape,realShape.transform.position,realShape.transform.rotation) as ShapeManager;

            followShape.name = "FollowShape";

            SpriteRenderer[] allSprite = followShape.GetComponentsInChildren<SpriteRenderer>();

            foreach (SpriteRenderer sr in allSprite)
            {
                sr.color = color;
            }
        }
        else 
        {
            followShape.transform.position = realShape.transform.position;
            followShape.transform.rotation=realShape.transform.rotation;
        }

            hitBottom = false;

        while (!hitBottom) 
        {
            followShape.DownMove();
            if (!board.CurrentPosition(followShape)) 
            {
                followShape.UpMove();
                hitBottom = true;
            }
        }
    }

    public void Reset()
    {
        Destroy(followShape.gameObject);
    }
}
