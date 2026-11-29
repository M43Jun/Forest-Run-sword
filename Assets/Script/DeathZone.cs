using UnityEngine;

/// <summary>
/// Trigger zone yang membunuh player (misal jurang / hazard).
/// Pasang pada GameObject dengan Collider2D (Is Trigger = true).
/// </summary>
public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.Die();
            }
        }
    }
}
