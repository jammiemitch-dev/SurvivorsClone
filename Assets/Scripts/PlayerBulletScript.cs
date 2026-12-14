using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
public class PlayerBulletScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public StatManager statManager;
    private int BulletTracker = 0;
    void Start()
    {
        statManager = GetComponent<StatManager>();
    }

    // Update is called once per frame
    void Update()
    {

        while (BulletTracker < statManager.EquippedBullets.Count)
        {
            StartCoroutine(SpawnBullet(
                statManager.EquippedBullets[BulletTracker]
            ));

            BulletTracker++;
        }

    }

    public IEnumerator SpawnBullet(GameObject bullet)
    {
        BulletData data = GetComponent<StatManager>().GetBulletData(bullet);


        while(true)
        {
            yield return new WaitForSeconds(data.CoolDownTime);

            var newbullet = Instantiate(bullet, GetComponent<PlayerMovement>().BulletSpawnPos, Quaternion.identity);
            newbullet.GetComponent<BulletBehaviour>().InitializeData(data);
        }
        
    }
}
