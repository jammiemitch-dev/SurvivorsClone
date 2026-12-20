using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    public GameObject player;
    public GameObject gameOverUIParent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(player == null)
        {
            gameOverUIParent.SetActive(true);
        }
        else
        {
            gameOverUIParent.SetActive(false);
        }
    }
}
