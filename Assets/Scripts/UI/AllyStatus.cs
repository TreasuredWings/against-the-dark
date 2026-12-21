using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AllyStatus : MonoBehaviour
{
    [field: SerializeField] public Ally AssignedAlly {get; private set;}
    [field: SerializeField] public TextMeshProUGUI TurnOrderDisplay {get; private set;}
    [field: SerializeField] public TextMeshProUGUI NameDisplay {get; private set;}
    [field: SerializeField] public AllyValueStatus HPDisplay {get; private set;}
    [field: SerializeField] public AllyValueStatus MPDisplay {get; private set;}

    private Color IdleColor = new Color32(65, 105, 225, 225);
    private Color ActiveColor = new Color32(100, 149, 237, 255);

    public void SetAlly(Ally newAlly)
    {
        AssignedAlly = newAlly;
        NameDisplay.text = AssignedAlly.Name;
    }

    public void UpdateValues()
    {
        if (AssignedAlly != null)
        {
            TurnOrderDisplay.gameObject.SetActive(!AssignedAlly.IsKnockedOut);
            TurnOrderDisplay.text = AssignedAlly.TurnNumber.ToString();
            HPDisplay.SetValues(AssignedAlly.HPMax, AssignedAlly.HP);
            MPDisplay.SetValues(AssignedAlly.MPMax, AssignedAlly.MP);
            if (AssignedAlly == InputManager.Instance.ActiveAlly)
            {
                GetComponent<Image>().color = ActiveColor;
            }
            else
            {
                GetComponent<Image>().color = IdleColor;
            }
        }
    }
}
