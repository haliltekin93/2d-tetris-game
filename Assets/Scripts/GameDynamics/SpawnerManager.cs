using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using DG.Tweening;

public class SpawnerManager : MonoBehaviour
{
    [SerializeField] ShapeManager[] allShape;
    [SerializeField] private Image[] shapeImages = new Image[2];

    private ShapeManager[] nextShape = new ShapeManager[2];

    public ShapeManager CreateShape() 
    {
        ShapeManager shape = null;

        shape = nextShapeTake();
        shape.gameObject.SetActive(true);
        shape.transform.position = transform.position;

        if (shape != null)
        {
            return shape;
        }
        else 
        {
            print("Dizi Boþ");
            return null;
        }
    
    }

    public void allNull() 
    {
        for (int i = 0; i < nextShape.Length; i++)
        {
            nextShape[i] = null;
        }

        fillTheRow();
    }

    void fillTheRow() 
    {
        for (int i = 0; i < nextShape.Length; i++)
        {
            if (!nextShape[i]) 
            {
                nextShape[i] = Instantiate(CreateRandomShape(), transform.position, Quaternion.identity) as ShapeManager;
                nextShape[i].gameObject.SetActive(false);
                shapeImages[i].sprite = nextShape[i].shapeShape;
            }
        }

        StartCoroutine(ShapeImageOpenRoutine());
    }

    IEnumerator ShapeImageOpenRoutine() 
    {
        for (int i = 0; i < shapeImages.Length; i++)
        {
            shapeImages[i].GetComponent<CanvasGroup>().alpha = 0f;
            shapeImages[i].GetComponent<RectTransform>().localScale = Vector3.zero;
        }

        yield return new WaitForSeconds(.1f);

        int counter = 0;

        while(counter< shapeImages.Length) 
        {
            shapeImages[counter].GetComponent<CanvasGroup>().DOFade(1, .6f);
            shapeImages[counter].GetComponent<RectTransform>().DOScale(1, .6f).SetEase(Ease.OutBack);
            counter++;
            yield return new WaitForSeconds(.4f);
        }
    }

    ShapeManager CreateRandomShape()
    {
        int randomShape = Random.Range(0, allShape.Length);

        if (allShape[randomShape])
        {
            return allShape[randomShape];
        }
        else
        {
            return null;
        }
    }

    ShapeManager nextShapeTake() 
    {
        ShapeManager prevShape = null;

        if (nextShape[0])
        {
            prevShape = nextShape[0];
        }

        for (int i = 1; i < nextShape.Length; i++)
        {
            nextShape[i - 1] = nextShape[i];
            shapeImages[i - 1].sprite = nextShape[i - 1].shapeShape;
        }
        nextShape[nextShape.Length - 1] = null;

        fillTheRow();

        return prevShape;
    }

    public ShapeManager CreateHandlerShape() 
    {
        ShapeManager handlerShape = null;

        handlerShape = Instantiate(CreateRandomShape(),transform.position,Quaternion.identity) as ShapeManager;
        handlerShape.transform.position = transform.position;
        return handlerShape;
    }
}
