using UnityEngine;
using UnityEngine.UI;

public class GameUIScript : MonoBehaviour
{
    
    public GameObject Book;
    public GameObject player;
    public RectTransform bookRectTransform;
    GameObject UpgradeButtons;
    public Slider EnemySlider;
    Text HealthText;
    Text WaveText;
    Text ExpText;

    EntityBehaviour playerEntityScript;
    StatManager statManager;
    public EnemyManagerScript enemyManagerScript;

    //OPEN / CLOSED
    public bool IsBookOpen = false;
    //closed transform;
    Vector3 closedPos = new Vector3(0, -220, 0);
    Vector3 openedPos = Vector3.zero;

    Vector3 closedScale = new Vector3(2.9f, 2, 1);
    Vector3 openedScale = new Vector3(4.5f, 3.1f, 1f);


    void Start()
    {
        player = GameObject.Find("Player");
        bookRectTransform = Book.GetComponent<RectTransform>();
        HealthText = Book.transform.GetChild(0).GetComponent<Text>();
        WaveText = Book.transform.GetChild(1).GetComponent<Text>();
        ExpText = Book.transform.GetChild(2).GetComponent<Text>();
        UpgradeButtons = Book.transform.GetChild(3).gameObject;
        playerEntityScript = player.GetComponent<EntityBehaviour>();
        statManager = player.GetComponent<StatManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if(player == null)
        {
            IsBookOpen = false;
        }





        EnemySlider.value = enemyManagerScript.TimeSinceLastWave;
        if(Input.GetKeyDown(KeyCode.I))
        {
            IsBookOpen = !IsBookOpen;
        }
        UpgradeButtons.SetActive(IsBookOpen);
        ///OPEN BOOK FOR UPGRADES OR MENU SCREEN NOT SURE YET
        if (IsBookOpen)
        {
            bookRectTransform.localPosition = Vector3.Lerp(bookRectTransform.localPosition, openedPos, 2 * Time.deltaTime);
            bookRectTransform.localScale = Vector3.Lerp(bookRectTransform.localScale, openedScale, 2 * Time.deltaTime);

            HealthText.text = "Points: " + statManager.Points.ToString();
            WaveText.text = "";
            ExpText.text = "";
            if(Vector3.Distance(bookRectTransform.localPosition,openedPos) < 10)
            {
                Time.timeScale = 0.01f;
            }
        }
        else
        {
            bookRectTransform.localPosition = Vector3.Lerp(bookRectTransform.localPosition, closedPos,5 * Time.deltaTime);
            bookRectTransform.localScale = Vector3.Lerp(bookRectTransform.localScale, closedScale, 5 * Time.deltaTime);

            HealthText.text = ("Health: " + playerEntityScript.Health);
            WaveText.text = ("Wave: " + enemyManagerScript.CurrentWave);
            ExpText.text = ("Exp: " + statManager.Experience + "/" + statManager.NeededExpereince);
            Time.timeScale = 1;

        }
    }
}
