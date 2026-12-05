using UnityEngine;

public class FallingSpike : MonoBehaviour
{
    public float fallGravity = 1f;
    public GameObject fallingS;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            fallingS.GetComponent<Rigidbody2D>().gravityScale = fallGravity;
        }
    }
}
