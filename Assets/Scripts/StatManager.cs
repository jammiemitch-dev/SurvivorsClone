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
    private EntityBehaviour entityBehaviour;
    public List<GameObject> EquippedBullets;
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
        //THIS IS JUST FOR TESTING 
        if(Input.GetKeyDown(KeyCode.J))
        {
            RuntimeBulletData[EquippedBullets[0]].CoolDownTime = 0.2f;
        }
    }

    public BulletData GetBulletData(GameObject bullet)
    {
        return RuntimeBulletData[bullet];
    }

    void PlayerLevelUp()
    {
        entityBehaviour.Health = 3;
        NeededExpereince = Experience * 2;
        Experience = 0;
        Level++;
        Points++;

        //rest of the level up stuff can go here----
        if(Level % 5 == 0)
        {

        }
    }

}
