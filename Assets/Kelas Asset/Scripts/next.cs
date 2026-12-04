using UnityEngine;
using UnityEngine.UI;

public class PPTController : MonoBehaviour
{
    public Texture[] slides;
    public RawImage display;

    public GameObject pptManager; // ⬅️ TAMBAHAN

    private int index = 0;

    void Start()
    {
        if (slides != null && slides.Length > 0)
        {
            display.texture = slides[index];
        }
    }
        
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

    public void ClosePPT()
    {
        pptManager.SetActive(false);
    }
}
