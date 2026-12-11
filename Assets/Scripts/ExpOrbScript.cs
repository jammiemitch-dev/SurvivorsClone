using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ExpOrbScript : MonoBehaviour
{
    NavMeshAgent agent;
    public GameObject player;
    public int XPAmount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player");
        agent.updateUpAxis = false;
        agent.updateRotation = false;

        gameObject.transform.localScale = new Vector3(XPAmount / 45f, XPAmount / 45f, 1);
        transform.rotation = Quaternion.Euler(0, 0, 0);

    }

    // Update is called once per frame
    void Update()
    {

        
        if (player != null)
        {
            agent.SetDestination(player.transform.position);
            //XP orb moves faster closer it is to the player
            float distanceToPlayer = Vector3.Distance(gameObject.transform.position, player.transform.position);
            //min speed = 0f || max = 10f;
            agent.speed = Mathf.Clamp(10f - distanceToPlayer, 0f, 10f);
        }
        else
        {
            agent.isStopped = true;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == player)
        {
            player.GetComponent<StatManager>().Experience += XPAmount;
            Destroy(gameObject);
        }
    }

}
