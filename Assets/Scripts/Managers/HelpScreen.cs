using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class HelpScreen : MonoBehaviour
{
    [Header("Page References")]
    public GameObject[] PageRefs;
    public Button NextButton;
    public Button PreviousButton;

    private int _page = 0;
    private int _lastPageIndex = 0;
    private int _pageMax;

    public void NextPage()
    {
        if (_page < _pageMax)
        {
            _lastPageIndex = _page;
            _page++;
        }
        UpdateDisplay();
    }

    public void PreviousPage()
    {
        if (_page > 0)
        {
            _lastPageIndex = _page;
            _page--;
        }
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        PageRefs[_lastPageIndex].SetActive(false);
        PageRefs[_page].SetActive(true);
        PreviousButton.interactable = _page != 0;
        NextButton.interactable = _page != _pageMax;
    }

    void Start()
    {
        _pageMax = PageRefs.Count() - 1;
    }
}
