using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class BulletBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public BulletData data;
    public BulletData OGDATA;
    public GameObject player;
    private Vector3 MoveDir;

    private AudioSource audio;
    private void Awake()
    {
        player = GameObject.Find("Player");
        audio = GetComponent<AudioSource>();
        audio.pitch = Random.Range(0.9f, 1.1f);
    }

    public void InitializeData(BulletData runtimeData)
    {
        data = runtimeData;
    }

    private void Start()
    {
        
        MoveDir = CalculateDirection();
        SetSizeAndSprite();
        StartCoroutine(BulletLifeTimeCounter(data.Lifetime));
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + MoveDir * data.Speed * Time.deltaTime;
        float angle = Vector2.SignedAngle(Vector2.up, MoveDir);
        transform.rotation = Quaternion.Euler(0, 0, angle);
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
                return Vector2.right;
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
                if (player.GetComponent<PlayerMovement>().SavedDir == Vector3.zero)
                {
                    return Vector2.right;
                }
                else
                {
                    return player.GetComponent<PlayerMovement>().SavedDir;
                }
                    
            }
            Vector2 EnemyDir = EnemyTransform.position - player.transform.position;
            return EnemyDir.normalized;
        }
    }

    public void SetSizeAndSprite()
    {
        transform.localScale = new Vector2(data.SizeX, data.SizeY);
        if(data.Sprite != null)
        {
            GetComponent<SpriteRenderer>().sprite = data.Sprite;
        }
        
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
        //i can almost guaranteee theres a much better way of doing this.
        foreach(GameObject gm in List)
        {
            if(Vector3.Distance(player.transform.position,gm.transform.position) < Vector3.Distance(player.transform.position,ClosestEnemy.transform.position))
            {
                ClosestEnemy = gm;
            }
        }

        return ClosestEnemy.transform;

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.GetComponent<EntityBehaviour>() != null)
        {
            collision.gameObject.GetComponent<EntityBehaviour>().DealDamage(data.Damage);
            collision.gameObject.GetComponent<EntityBehaviour>().KnockBack(gameObject);
            Destroy(gameObject);
        }
    }

}
