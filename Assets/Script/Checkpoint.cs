using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public GameObject winPanel;   // UI hiện thông báo thắng

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();

        if (player != null)
        {
            Debug.Log("Checkpoint reached!");

            // STOP movement
            player.enabled = false;

            // PLAY victory music
            MusicManager.Instance.PlayVictoryMusic();

            // SHOW win UI
            if (winPanel != null)
                winPanel.SetActive(true);
        }
    }
}
