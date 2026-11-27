using UnityEngine;
using DG.Tweening;
using System.Collections;
using Unity.VisualScripting;

public class IntroManager : MonoBehaviour
{
    public GameObject[] numbers;

    public GameObject numbersTransform;

    GameManager gameManager;

    private void Awake()
    {
        gameManager = GameObject.FindObjectOfType<GameManager>();
    }

    private void Start()
    {
        StartCoroutine(NumbersOpenRoutine());
    }

    IEnumerator NumbersOpenRoutine() 
    {
        yield return new WaitForSeconds(.1f);
        numbersTransform.GetComponent<RectTransform>().DORotate(Vector3.zero, .3f).SetEase(Ease.OutBack);
        numbersTransform.GetComponent<CanvasGroup>().DOFade(1, .3f);

        yield return new WaitForSeconds(.2f);

        int counter = 0;

        while (counter < numbers.Length) 
        {
            numbers[counter].GetComponent<RectTransform>().DOLocalMoveY(0, .5f);
            numbers[counter].GetComponent<CanvasGroup>().DOFade(1, .5f);

            numbers[counter].GetComponent<RectTransform>().DOScale(2f, .3f).SetEase(Ease.OutBounce).OnComplete(()=>
                numbers[counter].GetComponent<RectTransform>().DOScale(1f, .3f).SetEase(Ease.InBack));

            yield return new WaitForSeconds(1.5f);

            counter++;

            numbers[counter-1].GetComponent<RectTransform>().DOLocalMoveY(150f, .5f);

            yield return new WaitForSeconds(.1f);
        }

        numbersTransform.GetComponent<CanvasGroup>().DOFade(0, .5f).OnComplete(() =>
        {
            numbersTransform.transform.parent.gameObject.SetActive(false);

            gameManager.GameStart();
        });
    }
}
