using UnityEngine;
using UnityEngine.UI;

public class PabloHealth : MonoBehaviour 
{
    [Range(0, 3)] public int startHealth = 3 , currentHealth;

    public static bool isDead; // A static variable to check if Pablo is dead

    public Image health;
    public Sprite full;

    public Sprite hitOnce;

    public Sprite hitTwice;

    public Sprite death;

    private PabloRespawn pabloRespawn;

    private void Awake()
    {
        pabloRespawn = GetComponent<PabloRespawn>();
    }

    private void Start()
    {
        isDead = false;
        currentHealth = startHealth; // Sets the current health to the starting health at the beginning
    }

    private void Update()
    {
        if (currentHealth == 3)
        {
            health.sprite = full;
        }

        if (currentHealth == 2)
        {
            health.sprite = hitOnce;
        }

        if (currentHealth == 1)
        {
            health.sprite = hitTwice;
        }

        if (currentHealth <= 0 && !isDead)
        {
            health.sprite = death;
            isDead = true;
            Debug.Log("Pablo is dead");

            if (pabloRespawn != null)
            {
                pabloRespawn.Respawn();
            }
        }
    }

    public void TakeDamage(int amount)
    {
        AudioManager.Instance.Play(AudioManager.SoundType.Hurt);
        currentHealth = Mathf.Clamp(currentHealth - amount, 0, startHealth);
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, startHealth);
    }

    public void ResetHealth()
    {
        isDead = false;
        currentHealth = startHealth;

        if (health != null && full != null)
        {
            health.sprite = full;
        }
    }
}
