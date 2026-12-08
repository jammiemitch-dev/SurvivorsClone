using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float Speed;
    private Rigidbody2D rb2d;
    public Vector3 SavedDir;
    public Vector3 BulletSpawnPos;
    public GameObject Bullet;
    private EntityBehaviour entityBehaviour;
    public Animator Animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        entityBehaviour = GetComponent<EntityBehaviour>();
        Animator = GetComponentInChildren<Animator>();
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
            Animator.speed = 0.2f;
            SavedDir = MoveDir.normalized;
        }
        else
        {
            Animator.speed = 0;
        }

        if(SavedDir.x < 0)
        {
            GetComponentInChildren<SpriteRenderer>().flipX = true;
        }
        else
        {
            GetComponentInChildren<SpriteRenderer>().flipX = false;
        }


            transform.position = transform.position + MoveDir.normalized * Speed * Time.deltaTime;
        //-----------End of Movement Logic-------------



        
        BulletSpawnPos = transform.position + (SavedDir * 0.2f);

            
        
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
