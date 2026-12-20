using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class StatManager : MonoBehaviour
{
    public int Experience;
    public int NeededExpereince;
    public int Level;
    public int Points;
    public PlayerMovement playerMove;
    public GameObject EventText;
    private EntityBehaviour entityBehaviour;
    public List<GameObject> EquippedBullets;
    public List<GameObject> ALLBULLETS; // all bullets obtainable in game
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //this is to hold all the updated bulletdata during runtime as modifiying scriptable objects during runtime saves them to the editor.
    private Dictionary<GameObject, BulletData> RuntimeBulletData = new();
    void Start()
    {
        playerMove = GetComponent<PlayerMovement>();
        entityBehaviour = GetComponent<EntityBehaviour>();
        NeededExpereince = 30;


        foreach(GameObject bullet in EquippedBullets)
        {
            BulletData originaldat = bullet.GetComponent<BulletBehaviour>().OGDATA;
            RuntimeBulletData.Add(bullet, Instantiate(originaldat));
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Experience >= NeededExpereince)
        {
            PlayerLevelUp();
        }
    }

    public BulletData GetBulletData(GameObject bullet)
    {
        return RuntimeBulletData[bullet];
    }

    void PlayerLevelUp()
    {
        EventText.GetComponent<EventTextScript>().ShowEventText("player level up!!");

        entityBehaviour.Health = 3;
        NeededExpereince = (short)(Experience * 1.5f);
        Experience = 0;
        Level++;
        Points = Points + 3;

        //rest of the level up stuff can go here----
        if(Level % 3 == 0) // if level is increment of 5 check if theres any new bullets to add and add one.
        {
            if(ALLBULLETS.Count == 0)
            {
                return;
            }


            int choice = Random.Range(0, ALLBULLETS.Count);

            EquippedBullets.Add(ALLBULLETS[choice]);
            EventText.GetComponent<EventTextScript>().ShowEventText("obtained " + ALLBULLETS[choice].name + " !");
            BulletData originaldat = ALLBULLETS[choice].GetComponent<BulletBehaviour>().OGDATA;
            RuntimeBulletData.Add(ALLBULLETS[choice], Instantiate(originaldat));
            EquippedBullets.Add(ALLBULLETS[choice]);
            ALLBULLETS.Remove(ALLBULLETS[choice]);
        }
    }

}
