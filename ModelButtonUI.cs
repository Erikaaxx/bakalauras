using UnityEngine;
using UnityEngine.UI;

public class ModelButtonUI : MonoBehaviour
{
    [Header("Refs")]
    public int modelIndex;
    public TapPlace_MIN placer;
    public Image buttonImage;

    [Header("Colors")]
    public Color activeColor = new Color32(96, 150, 255, 255);
    public Color inactiveColor = new Color32(255, 255, 255, 70);

    void Update()
    {
        if (placer == null || buttonImage == null) return;

        buttonImage.color = (placer.selectedIndex == modelIndex) ? activeColor : inactiveColor;
    }
}