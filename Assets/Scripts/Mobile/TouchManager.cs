using UnityEngine;
using TMPro;
using UnityEngine.Rendering.LookDev;

public class TouchManager : MonoBehaviour
{
    public delegate void OnTouchDelegate(Vector2 swipePos);

    public static event OnTouchDelegate DragEvent;
    public static event OnTouchDelegate SwipeEvent;
    public static event OnTouchDelegate TapEvent;

    private Vector2 OnTouchMove;

    [Range(50, 250)]
    public int minDragScale = 100;

    [Range(20,250)]
    public int minDragRange = 50;

    public bool txtisPositive = false;

    private float clickMaxTime = 0f;
    public float screenClickTime = .1f;

    void Click() 
    {
        if(TapEvent != null) 
        {
            TapEvent(OnTouchMove);
        }
    }

    void OnDrag()
    {
        if(DragEvent != null) 
        {
            DragEvent(OnTouchMove);
        }
    }

    void DragEnd() 
    {
        if (SwipeEvent != null)
        {
            SwipeEvent(OnTouchMove);
        }
    }

    string OnDragDiag(Vector2 OnDragMove) 
    {
        string direction = "";

        if(Mathf.Abs(OnDragMove.x) > Mathf.Abs(OnDragMove.y)) 
        {
            direction = (OnDragMove.x >= 0) ? "right" : "left";
        }
        else
        {
            direction = (OnDragMove.y >= 0) ? "up" : "down";
        }

        return direction;
    }

    private void Update()
    {
        if (Input.touchCount > 0) 
        {
            Touch touch = Input.touches[0];

            if (touch.phase == TouchPhase.Began) 
            {
                OnTouchMove = Vector2.zero;
                clickMaxTime = Time.time + screenClickTime;
            }
            else if(touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary) 
            {
                OnTouchMove += touch.deltaPosition;

                if(OnTouchMove.magnitude > minDragScale) 
                {
                    OnDrag();
                }
            }
            else if(touch.phase == TouchPhase.Ended) 
            {
                if (OnTouchMove.magnitude < minDragScale)
                {
                    DragEnd();
                }
                else if(Time.time > clickMaxTime)
                {
                    Click();
                }
            }
        }
    }
}
