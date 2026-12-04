using UnityEngine;
using System.Collections.Generic;
public class EnemyManagerScript : MonoBehaviour
{
    [SerializeField] int CurrentWave = 1;
    int BaseEnemyCount = 3;
    int EnemyMultipler = 7;
    List<GameObject> EnemyList = new List<GameObject>();
    public GameObject TestEnemy;
    
   
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        foreach(GameObject gm in EnemyList)
        {
            if(gm == null)
            {
                EnemyList.Remove(gm);
            }
        }

        if(Input.GetKeyDown(KeyCode.P))
        {
            NewWave();
        }
    }

    void NewWave()
    {
        int NewEnemyCount = (BaseEnemyCount + CurrentWave * EnemyMultipler);
        for (int i = 0; i < NewEnemyCount;i++)
        {
            Vector2 vector = FindRandomPoint();
            var e = Instantiate(TestEnemy, vector, Quaternion.identity);
            EnemyList.Add(e);
        }
        CurrentWave++;
    }

    private Vector2 FindRandomPoint()
    {
        float Xpos = Random.Range(-30, 30);
        float Ypos = Random.Range(-30, 30);


        Vector2 SpawnPoint = new Vector2(Xpos, Ypos);

        return SpawnPoint;
    }
}
