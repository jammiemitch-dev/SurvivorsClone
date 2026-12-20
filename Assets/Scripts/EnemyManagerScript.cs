using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;
using Unity.VisualScripting;
using NavMeshPlus.Components;
public class EnemyManagerScript : MonoBehaviour
{
    //this scripts throws an error on occasion when modifying EnemyList.
    //Not 100% sure why but game works for now so maybe ill get back to it maybe not.

    public int CurrentWave = 1;
    int BaseEnemyCount = 5;
    int EnemyMultipler = 8;
    List<GameObject> EnemyList = new List<GameObject>();
    public List<GameObject> EnemySpawnList = new List<GameObject>(); // instantiate random enemy from list. Add to list dependant on current wave
    int EnemySpawnListMax = 1;
    public float TimeSinceLastWave = 0;
    GameObject player;
    void Start()
    {
        player = GameObject.Find("Player");
        NewWave();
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

        if(player != null)
        {
            TimeSinceLastWave = TimeSinceLastWave + Time.deltaTime;
        }
       

        if (TimeSinceLastWave > 20)
        {
            NewWave();
        }


        //Either make waves time based or enemy count based...
    }

    void NewWave()
    {
        TimeSinceLastWave = 0;
        int NewEnemyCount = (BaseEnemyCount + CurrentWave * EnemyMultipler);
        for (int i = 0; i < NewEnemyCount;i++)
        {
            Vector2 vector = FindRandomPoint();
            // + 1 because Range Max isnt inclusive;
            int EnemyChoice = Random.Range(0, EnemySpawnListMax);

            var e = Instantiate(EnemySpawnList[EnemyChoice], vector, Quaternion.identity,transform);
            EnemyList.Add(e);
        }
        CurrentWave++;

        if(CurrentWave % 3 == 0 && EnemySpawnListMax < EnemySpawnList.Count)
        {
            EnemySpawnListMax++;
        }
    }
    //THIS NEEDS MODIFIED TO FIND A POINT IN THE NAVMESH A CERTAIN DISTANCE FROM THE PLAYER
    private Vector2 FindRandomPoint()
    {
        
        float Xpos = Random.Range(-50, 50);
        float Ypos = Random.Range(-50, 50);


        Vector2 SpawnPoint = new Vector2(Xpos, Ypos);

        return SpawnPoint;
    }

}
