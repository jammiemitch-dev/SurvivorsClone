using UnityEngine;
using UnityEngine.UI;

public class GameUIScript : MonoBehaviour
{
    
    public GameObject Book;
    public GameObject player;
    Text HealthText;
    Text WaveText;
    Text ExpText;

    EntityBehaviour playerEntityScript;
    StatManager statManager;
    public EnemyManagerScript enemyManagerScript;
    

    void Start()
    {
        player = GameObject.Find("Player");

        HealthText = Book.transform.GetChild(0).GetComponent<Text>();
        WaveText = Book.transform.GetChild(1).GetComponent<Text>();
        ExpText = Book.transform.GetChild(2).GetComponent<Text>();

        playerEntityScript = player.GetComponent<EntityBehaviour>();
        statManager = player.GetComponent<StatManager>();
        
    }

    // Update is called once per frame
    void Update()
    {
        HealthText.text = ("Health: " + playerEntityScript.Health);
        WaveText.text = ("Wave: " + enemyManagerScript.CurrentWave);
        ExpText.text = ("Exp: " + statManager.Experience + "/" + statManager.NeededExpereince);
    }
}
