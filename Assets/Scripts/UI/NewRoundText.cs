using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class NewRoundText : MonoBehaviour
{
    [field: SerializeField] public TextMeshProUGUI Text {get; private set;}
    [field: SerializeField] public RectTransform RTransform {get; private set;}
    [field: SerializeField] public float QuickSpeed {get; private set;} = 400f;
    [field: SerializeField] public float SlowSpeed {get; private set;} = 200f;
    [field: SerializeField] public float SlowZoneSize {get; private set;} = 200f;

    private float _slowZoneStart;
    private float _slowZoneEnd;
    private float _killZone;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float midline = Screen.width / 2;
        _slowZoneStart = midline - SlowZoneSize;
        _slowZoneEnd = midline + SlowZoneSize;
        _killZone = Screen.width + 500;
    }

    public void SetText(string item, int number)
    {
        Text.text = item + " " + number.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        // If you're in the slow zone, use the slow speed, otherwise use the fast speed
        float speed = QuickSpeed;
        if (transform.position.x > _slowZoneStart && transform.position.x < _slowZoneEnd) speed = SlowSpeed;
        transform.position += new Vector3(speed, 0, 0) * Time.deltaTime;
        if (transform.position.x > _killZone)
        {
            Destroy(gameObject);
        }
    }
}
