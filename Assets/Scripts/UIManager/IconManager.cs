using UnityEngine;
using UnityEngine.UI;

public class IconManager : MonoBehaviour
{
    public Sprite openIcon;
    public Sprite closeIcon;

    private Image iconImg;

    public bool currentIconStatus = true;

    private void Start()
    {
        iconImg = GetComponent<Image>();

        iconImg.sprite = (currentIconStatus) ? openIcon : closeIcon;
    }

    public void IconOnOff(bool iconStatus) 
    {
        if(!iconImg || !openIcon || !closeIcon) 
        {
            return;
        }

        iconImg.sprite = (iconStatus) ? openIcon : closeIcon;
    }
}
