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

    //CHANGE THIS ONCE FOR MULTIPLE BULLETS LATER ON!
    GameObject bullet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bullet = statManager.EquippedBullets[0];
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
        //random BulletChoice;
        int bulletchoice = Random.Range(0, statManager.EquippedBullets.Count);
        bullet = statManager.EquippedBullets[bulletchoice];
        BulletData OgRef = bullet.GetComponent<BulletBehaviour>().OGDATA;
        upgrade = (UpgradeTypes)Random.Range(0, 4);
        switch (upgrade)
        {

            case UpgradeTypes.Cooldown:
                value = -0.1f; // negative to make cooldown faster
                break;

            case UpgradeTypes.Speed:
                value = Random.Range(OgRef.Speed * 0.1f, OgRef.Speed * 0.3f);
                break;

            case UpgradeTypes.Damage:
                value = Random.Range(OgRef.Damage * 0.2f,OgRef.Damage * 0.5f);
                break;

            case UpgradeTypes.LifeTime:
                value = Random.Range(OgRef.Lifetime * 0.3f,OgRef.Lifetime *0.7f);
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


    public void OnUpgradeButtonPress()
    {
        if(statManager.Points <= 0)
        {
            return;
        }
        statManager.Points--;
        BulletData data = statManager.GetBulletData(bullet);
        // i know that doing the same switch case probably isnt the best way of doing this but i've not got time to think of another solution
        switch(upgrade)
        {
            case UpgradeTypes.Speed:
                data.Speed = data.Speed + value;
                break;

            case UpgradeTypes.LifeTime:
                data.Lifetime = data.Lifetime + value;
                break;

            case UpgradeTypes.Damage:
                data.Damage = data.Damage + value;
                break;

            case UpgradeTypes.Cooldown:
                data.CoolDownTime = data.CoolDownTime + value; // adding value since it was already set negative earlier
                break;

        }
        GenerateUpgrade(); // change upgrade after,
    }
}
