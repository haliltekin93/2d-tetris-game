using UnityEngine;

public class ikinciKareController : MonoBehaviour
{
    private void OnEnable()
    {
        EventManager.OnClicked += NesneyiCevir;
    }

    private void OnDisable()
    {
        EventManager.OnClicked -= NesneyiCevir;
    }

    void NesneyiCevir() 
    {
        transform.Rotate(new Vector3(0, 0, 30));
    }
}
