using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private bool isActivated = false; //Замок: false = открыт, true = уже пройден

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && isActivated == false)
        {
            isActivated = true;
            collision.GetComponent<PlayerRespawn>().SetCheckPoint(transform.position);
        }
    }
}
