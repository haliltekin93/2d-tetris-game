using System.Collections;
using UnityEngine;

public class ShapeManager : MonoBehaviour
{
    [SerializeField] private bool turn = true;

    public Sprite shapeShape;

    GameObject[] settleEffects;

    //string effectName = "settleEffect";

    private void Start()
    {
        settleEffects = GameObject.FindGameObjectsWithTag("settleEffect");
    }

    public void settleEffect() 
    {
        int counter = 0;

        foreach (Transform child in gameObject.transform)
        {
            if (settleEffects[counter]) 
            {
                settleEffects[counter].transform.position = new Vector3(child.position.x, child.position.y, 0f);

                ParticleManager particleManager = settleEffects[counter].GetComponent<ParticleManager>();

                if (particleManager)
                {
                    particleManager.PlayEffect();
                }
            }

            counter++;
        }
    }

    public void LeftMove() //Sola hareket
    {
        transform.Translate(Vector3.left, Space.World);
    }

    public void RightMove() //Saða hareket
    {
        transform.Translate(Vector3.right, Space.World);
    }

    public void DownMove() //Aþaðýya hareket
    {
        transform.Translate(Vector3.down,Space.World);
    }

    public void UpMove() //Yukarýya hareket
    {
        transform.Translate(Vector3.up, Space.World);
    }

    public void RightTurn() //Saða dön
    {
        if (turn) 
        {
            transform.Rotate(0, 0, -90);
        }
    }
    public void LeftTurn() //Sola dön
    {
        if (turn)
        {
            transform.Rotate(0, 0, 90);
        }
    }

    IEnumerator MoveRoutine() 
    {
        while (true) 
        {
            DownMove();
            yield return new WaitForSeconds(.25f);
        }
    }

    public void ClockisTurn(bool clockTurn) 
    {
        if (clockTurn) 
        {
            RightTurn();
        }
        else 
        {
            LeftTurn();
        }
    }
}
