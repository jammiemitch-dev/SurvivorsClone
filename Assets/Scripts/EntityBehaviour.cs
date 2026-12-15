using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EntityBehaviour : MonoBehaviour
{
    //This script contains all functions that an entity (i.e. Player or Enemy) may need to use


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody2D rb2d;
    private SpriteRenderer sprRndr;
    public Sprite DamagedSprite;
    [SerializeField] private float KnockBackForce = 5f;
    public float Health = 3;
    public Color flashcolor;
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        sprRndr = GetComponentInChildren<SpriteRenderer>();
        
    }

    public void Update()
    {
        if(Health <= 2 && DamagedSprite != null)
        {
            UpdateDamagedSprite();
        }
    }
    //knocks back object and flashes red
    public void KnockBack(GameObject other)
    {
        Vector3 KnockbackVector = transform.position - other.transform.position;
        KnockbackVector = KnockbackVector.normalized;
        StartCoroutine(FlashColor(flashcolor,0.3f));
        rb2d.AddForce(KnockbackVector * KnockBackForce,ForceMode2D.Impulse);
    }

    //makes object flash color for a short duration
    public IEnumerator FlashColor(Color color,float seconds)
    {
        sprRndr.color = color;
        yield return new WaitForSeconds(seconds);
        sprRndr.color = Color.white;
    }

    public void DealDamage(float amount)
    {
        Health = Health - amount;
        if(Health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void UpdateDamagedSprite()
    {
        sprRndr.sprite = DamagedSprite;
    }
}
