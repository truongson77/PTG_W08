using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public int healAmount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();

        if (player != null)
        {
            player.ChangeHealth(healAmount);
            player.PlayPickupSound();
            player.ChangeHealth(1); 
            Debug.Log("Collected item. Heal: " + healAmount);
            Destroy(gameObject);
               
        }
    }
}
