using UnityEngine;
using UnityEngine.UI;

public class GameUIScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Text HealthText;
    [SerializeField] Text WaveText;
    [SerializeField] Text ExpText;
    public EntityBehaviour playerEntityScript;
    public EnemyManagerScript enemyManagerScript;
    public StatManager statManager;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HealthText.text = ("Health: " + playerEntityScript.Health);
        WaveText.text = ("Wave: " + enemyManagerScript.CurrentWave);
        ExpText.text = ("EXP: " + statManager.Experience + " / " + statManager.NeededExpereince);
    }
}
