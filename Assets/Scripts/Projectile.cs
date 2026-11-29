using UnityEngine;

public class Projectile : MonoBehaviour
{

    private Vector2 direction;
    private float damage;
    private float speed;
    private float pierceLeft;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private float GetDamage()
    {
        return damage;
    }

    //ToDo add upgradable stats for projectile
}
