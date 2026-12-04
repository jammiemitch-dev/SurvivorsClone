using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float Speed;
    Rigidbody2D rb2d;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

        //------------Movement Logic-----------------
        float HorizontalInput = Input.GetAxis("Horizontal");
        float VerticalInput = Input.GetAxis("Vertical");


        Vector3 MoveDir = new Vector2(HorizontalInput, VerticalInput);

        transform.position = transform.position + MoveDir * Speed * Time.deltaTime;
        //-----------End of Movement Logic-------------
    }

}
