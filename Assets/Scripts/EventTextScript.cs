using UnityEngine;
using UnityEngine.UI;

public class EventTextScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Text EventText;
    public float TextFadeSpeed;
    void Start()
    {
        EventText = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if(EventText.color.a > 0)
        {
            Color UpdatedTextColor = EventText.color;
            UpdatedTextColor.a = EventText.color.a - TextFadeSpeed * Time.deltaTime;
            EventText.color = UpdatedTextColor;
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            ShowEventText("hello ho ho!!");
        }
    }



    public void ShowEventText(string eventstring)
    {
        EventText.text = eventstring;
        Color textCol = Color.yellow;
        textCol.a = 1;
        EventText.color = textCol;
    }
}
