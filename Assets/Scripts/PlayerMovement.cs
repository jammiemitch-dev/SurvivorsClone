using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float Speed;
    private Rigidbody2D rb2d;
    public Vector3 SavedDir;
    public GameObject Bullet;
    private EntityBehaviour entityBehaviour;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        entityBehaviour = GetComponent<EntityBehaviour>();
    }

    // Update is called once per frame
    void Update()
    {

        //------------Movement Logic-----------------
        float HorizontalInput = Input.GetAxisRaw("Horizontal");
        float VerticalInput = Input.GetAxisRaw("Vertical");
        Vector3 MoveDir = new Vector2(HorizontalInput, VerticalInput);

        //saves the last player input for bullets to later use
        if (HorizontalInput != 0 || VerticalInput != 0)
        {

            SavedDir = MoveDir.normalized;
        }


        transform.position = transform.position + MoveDir.normalized * Speed * Time.deltaTime;
        //-----------End of Movement Logic-------------



        //------Test Bullet Logic--------
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 SpawnPos = transform.position + (SavedDir * 0.2f);

            Instantiate(Bullet, SpawnPos, Quaternion.identity);
            
        }
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            entityBehaviour.DealDamage(1);
            entityBehaviour.KnockBack(collision.gameObject);
        }
    }
}
