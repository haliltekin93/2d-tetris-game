using UnityEngine;

public class birinciKareController : MonoBehaviour
{
    private void OnEnable()
    {
        EventManager.OnClicked += RenkDegistir;
    }

    private void OnDisable()
    {
        EventManager.OnClicked -= RenkDegistir;
    }

    void RenkDegistir() 
    {
        Color color = new Color(Random.value, Random.value, Random.value);
        GetComponent<SpriteRenderer>().color = color;
    }
}
