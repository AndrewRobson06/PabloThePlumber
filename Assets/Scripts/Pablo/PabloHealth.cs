using UnityEngine;

public class PabloHealth : MonoBehaviour 
{
    [Range(0, 3)] public int startHealth = 3 , currentHealth;

    public static bool isDead; // A static variable to check if Pablo is dead

    private void Start()
    {
        isDead = false;
        currentHealth = startHealth; // Sets the current health to the starting health at the beginning
    }

    private void Update()
    {
        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            Debug.Log("Pablo is dead");
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
    }

}
