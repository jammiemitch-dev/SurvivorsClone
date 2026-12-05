using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class BulletBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public BulletData data;
    public GameObject player;
    private Vector3 MoveDir;
    private void Start()
    {
        player = GameObject.Find("Player");
        MoveDir = CalculateDirection();
        SetSize();
        StartCoroutine(BulletLifeTimeCounter(data.Lifetime));
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + MoveDir * data.Speed * Time.deltaTime;
    }

    public IEnumerator BulletLifeTimeCounter(float LifeTime)
    {
        yield return new WaitForSeconds(LifeTime);
        Destroy(gameObject);
    }


    public Vector2 CalculateDirection()
    {

        if(!data.IsTracking)
        {
            //edge case for if the player has not started moving yet.
            if(player.GetComponent<PlayerMovement>().SavedDir == Vector3.zero)
            {
                return Vector2.down;
            }
            else
            {
                return player.GetComponent<PlayerMovement>().SavedDir;
            }
        }

        else
        {
            Transform EnemyTransform = FindNearestEnemy();
            //edge case if theres no enemys on screen || hopefully should never run as bullets should only fire if theres enemys left
            if(EnemyTransform == null)
            {
                return player.GetComponent<PlayerMovement>().SavedDir;
            }
            Vector2 EnemyDir = EnemyTransform.position - player.transform.position;
            return EnemyDir.normalized;
        }
    }

    public void SetSize()
    {
        transform.localScale = new Vector2(data.SizeX, data.SizeY);
    }


    //Loops through every enemy in scene and picks closest
    public Transform FindNearestEnemy()
    {
        //ONCE ENEMYMANAGER SCRIPT MADE MOVE THIS LINE THERE VVVVVV
        GameObject[] List = GameObject.FindGameObjectsWithTag("Enemy");

        if (List.Length == 0)
        {
            return null;
        }
        GameObject ClosestEnemy = List[0];

        foreach(GameObject gm in List)
        {
            if(Vector3.Distance(player.transform.position,gm.transform.position) < Vector3.Distance(player.transform.position,ClosestEnemy.transform.position))
            {
                ClosestEnemy = gm;
            }
        }

        return ClosestEnemy.transform;

    }

}
