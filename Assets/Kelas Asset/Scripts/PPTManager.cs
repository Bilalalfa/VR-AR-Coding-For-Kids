using UnityEngine;
using UnityEngine.UI;

public class PPTManager : MonoBehaviour
{
    public Texture[] slides;
    public RawImage display;

    private int index = 0;

    public void NextSlide()
    {
        if (slides == null || slides.Length == 0) return;

        index++;
        if (index >= slides.Length) index = 0;

        display.texture = slides[index];
    }

    public void PrevSlide()
    {
        if (slides == null || slides.Length == 0) return;

        index--;
        if (index < 0) index = slides.Length - 1;

        display.texture = slides[index];
    }
}