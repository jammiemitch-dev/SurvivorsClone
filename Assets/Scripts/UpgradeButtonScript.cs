using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButtonScript : MonoBehaviour
{
    public StatManager statManager;
    enum UpgradeTypes
    {   
        Speed,
        Cooldown,
        Damage,
        LifeTime,
    }

    UpgradeTypes upgrade;
    float value;
    //TEXT STUFF;
    //Text BulletType;
    Text UpgradeTypeText;
    Text UpgradeAmountText;
    Image BulletImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpgradeTypeText = gameObject.transform.GetChild(1).GetComponent<Text>();
        UpgradeAmountText = gameObject.transform.GetChild(2).GetComponent<Text>();
        BulletImage = gameObject.transform.GetChild(3).GetComponent<Image>();
        GenerateUpgrade();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void GenerateUpgrade()
    {
        //make this random after
        GameObject bullet = statManager.EquippedBullets[0];
        upgrade = (UpgradeTypes)Random.Range(0, 4);
        switch (upgrade)
        {

            case UpgradeTypes.Cooldown:
                value = -0.1f; // negative to make cooldown faster
                break;

            case UpgradeTypes.Speed:
                value = Random.Range(0.3f, 1);
                break;

            case UpgradeTypes.Damage:
                value = 1;
                break;

            case UpgradeTypes.LifeTime:
                value = 1;
                break;
        }

        //UPDATE TEXT
        UpgradeTypeText.text = upgrade.ToString();

        //Add a little + to the upgradetext to make it more obvious
        if(value > 0)
        {
            UpgradeAmountText.text = "+" + value.ToString();
        }
        else
        {
            UpgradeAmountText.text = value.ToString();

        }
        BulletImage.sprite = bullet.GetComponent<BulletBehaviour>().data.Sprite;
    }
}
