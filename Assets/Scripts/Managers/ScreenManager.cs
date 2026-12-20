using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    public static ScreenManager inst;

    public GameObject HelpScreen;

    public void ShowHelp()
    {
        HelpScreen.SetActive(true);
    }

    public void HideHelp()
    {
        HelpScreen.SetActive(false);
    }

    void Awake()
    {
        inst = this;
    }
}
