using UnityEngine;
using System.Collections.Generic;
public class EnemyManagerScript : MonoBehaviour
{
    public int CurrentWave = 1;
    int BaseEnemyCount = 3;
    int EnemyMultipler = 7;
    List<GameObject> EnemyList = new List<GameObject>();
    public List<GameObject> EnemySpawnList = new List<GameObject>(); // instantiate random enemy from list. Add to list dependant on current wave
    public int EnemySpawnListMax;
    public GameObject TestEnemy;
    
   
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        foreach(var gm in EnemyList)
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


        //Either make waves time based or enemy count based...
    }

    void NewWave()
    {
        int NewEnemyCount = (BaseEnemyCount + CurrentWave * EnemyMultipler);
        for (int i = 0; i < NewEnemyCount;i++)
        {
            Vector2 vector = FindRandomPoint();
            // + 1 because Range Max isnt inclusive;
            int EnemyChoice = Random.Range(0, EnemySpawnListMax + 1);

            var e = Instantiate(EnemySpawnList[EnemyChoice], vector, Quaternion.identity,transform);
            EnemyList.Add(e);
        }
        CurrentWave++;
    }

    private Vector2 FindRandomPoint()
    {
        float Xpos = Random.Range(-20, 20);
        float Ypos = Random.Range(-20, 20);


        Vector2 SpawnPoint = new Vector2(Xpos, Ypos);

        return SpawnPoint;
    }

    void UpdateEnemyList()
    {

    }

}
