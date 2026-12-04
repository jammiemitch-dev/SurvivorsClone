using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public BulletData data;
    public Rigidbody2D rb2d;
    public GameObject player;
    private Vector3 MoveDir;

    private void Start()
    {
        player = GameObject.Find("Player");

        rb2d = GetComponent<Rigidbody2D>();
        
        MoveDir = CalculateDirection();
        SetSize();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + MoveDir * data.Speed * Time.deltaTime;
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
                return player.GetComponent<PlayerMovement>().SavedDir.normalized;
            }
        }



        return new Vector2(0,0);
    }

    public void SetSize()
    {
        transform.localScale = new Vector2(data.SizeX, data.SizeY);
    }
}
