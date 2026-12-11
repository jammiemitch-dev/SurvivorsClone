using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class StatManager : MonoBehaviour
{
    public int Experience;
    public int NeededExpereince;
    public int Level;
    public PlayerMovement playerMove;
    private EntityBehaviour entityBehaviour;
    public List<GameObject> EquippedBullets;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMove = GetComponent<PlayerMovement>();
        entityBehaviour = GetComponent<EntityBehaviour>();
        NeededExpereince = 30;
    }

    // Update is called once per frame
    void Update()
    {
        if(Experience >= NeededExpereince)
        {
            PlayerLevelUp();
        }
    }


    void PlayerLevelUp()
    {
        entityBehaviour.Health = 3;
        NeededExpereince = Experience * 2;
        Experience = 0;
        Level++;

        //rest of the level up stuff can go here----
        if(Level % 5 == 0)
        {

        }
    }

}
