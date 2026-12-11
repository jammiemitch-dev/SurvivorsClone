using UnityEngine;

public class TimerScript : MonoBehaviour
{
    GameObject player;
    public float Timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        Timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(player != null)
        {
            Timer = Timer + Time.deltaTime;
        }
        
    }
}
