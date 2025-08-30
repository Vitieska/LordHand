using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damageAmount = 15;
    public float damageInterval = 3f; // a cada 3 segundos
    private float damageTimer;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            damageTimer -= Time.deltaTime;

            if (damageTimer <= 0f)
            {
                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damageAmount);
                }
                damageTimer = damageInterval; // reinicia o timer
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            damageTimer = 0f; // reset ao sair da área
        }
    }
}