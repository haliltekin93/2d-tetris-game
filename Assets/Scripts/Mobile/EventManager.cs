using UnityEngine;

public class EventManager : MonoBehaviour
{
    public delegate void ClickAction();

    public static event ClickAction OnClicked;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A)) 
        {
            if (OnClicked != null) 
                OnClicked();
        }
    }
}
