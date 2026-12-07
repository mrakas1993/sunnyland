using UnityEngine;

public class turret : MonoBehaviour
{
    public Transform firePoint;
    public Rigidbody2D bulletRb;
    public float fireRate = 1.5f;
    public float bulletSpeed = 5f;

    private float timer;


    // Update is called once per frame
    void Update()
    {
        timer = timer + Time.deltaTime;
        if (timer >= fireRate)
        {
            timer = 0;
            Rigidbody2D bullet = Instantiate(bulletRb,firePoint.position,Quaternion.identity);
            bullet.linearVelocity = Vector2.left * bulletSpeed;
            Destroy(bullet.gameObject, 3f);
        }
    }
}
