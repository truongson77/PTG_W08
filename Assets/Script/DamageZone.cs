using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public int damage = -1;

    private void OnTriggerStay2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();

        if (player != null)
        {
            player.ChangeHealth(damage);
        }
    }
}
