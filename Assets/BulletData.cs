using UnityEngine;

[CreateAssetMenu(fileName = "BulletData", menuName = "Scriptable Objects/BulletData")]
public class BulletData : ScriptableObject
{
    public float Speed;
    public float SizeX, SizeY;
    public float Damage;
    public float CoolDownTime;
    public float Lifetime;
    public int BulletAmount;
    public bool IsTracking;
    public Sprite Sprite;


    //Use to level up BulletData | DataVariable is one of the variables above
    //Hopefully this works the way i think :?
    public void LevelUp(float DataVariable,float amount)
    {
        DataVariable = DataVariable + amount;
    }

}
