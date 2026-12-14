using UnityEngine;

[CreateAssetMenu(fileName = "BulletData", menuName = "Scriptable Objects/BulletData")]
public class BulletData : ScriptableObject
{
    public float Speed;
    public float SizeX, SizeY;
    public float Range; // how far an enemy has to be before the projectile autofires ( if Istracking is enabled)
    public float Damage;
    public float CoolDownTime; // time between shots
    public float Lifetime; // how long a projectile stays alive after being instantiated
    public int BulletAmount; // amount of projectiles per shot
    public bool IsTracking; // if projectile should target nearest enemy or not
    public Sprite Sprite;


    //Use to level up BulletData | DataVariable is one of the variables above
    //Hopefully this works the way i think :?
    public void LevelUp(float DataVariable, float amount)
    {
        DataVariable = DataVariable + amount;
    }

}
