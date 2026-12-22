using UnityEngine;

public class XPorbCleanupScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        GameObject[] XpOrbs = GameObject.FindGameObjectsWithTag("XpOrb");

        foreach(GameObject xp in XpOrbs)
        {
            Destroy(xp);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
