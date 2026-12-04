using UnityEngine;
using TMPro;

public class WelcomeName : MonoBehaviour
{
    public TMP_Text welcomeText;
    public TMP_Text instructionText;

    void Start()
    {
        string nama = PlayerPrefs.GetString("NamaUser", "Teman");

        if (welcomeText != null)
            welcomeText.text = "Welcome, " + nama + "!";

        if (instructionText != null)
            instructionText.text =
                                   "Get ready for a fun learning adventure! In this virtual world, " +
                                   "you can look around, explore, and interact with cool objects all around you.\n\n"
                                   ;
        Invoke(nameof(HideUI), 5f);
    }

    void HideUI()
    {
        gameObject.SetActive(false);
    }
}