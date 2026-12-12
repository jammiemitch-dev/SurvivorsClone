using UnityEngine;
using UnityEngine.AI;
public class EnemyBehaviour : MonoBehaviour
{
    public float Speed;
    public Transform PlayerTransform;
    private NavMeshAgent agent;
    private EntityBehaviour entityBehaviour;
    private GameObject player;
    public GameObject XPORB;
    public int XPORBAMOUNT;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        entityBehaviour = GetComponent<EntityBehaviour>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = Speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.transform.position);

            if(transform.position.x - player.transform.position.x < 0)
            {
                GetComponentInChildren<SpriteRenderer>().flipX = false;
            }
            else
            {
                GetComponentInChildren<SpriteRenderer>().flipX = true;
            }
        }
        else
        {
            agent.isStopped = true;
        }

        
    }

   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            entityBehaviour.KnockBack(collision.gameObject);
            entityBehaviour.DealDamage(1);
            Destroy(collision.gameObject); // hopefully a temp way of destroying bullets
        }
    }

    private void OnDisable()
    {
        GameObject XPobj = XPORB;
        XPobj.GetComponent<ExpOrbScript>().XPAmount = XPORBAMOUNT;
        Instantiate(XPobj, transform.position, Quaternion.identity);
    }
}
