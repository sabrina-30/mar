public class HealthHandler
{
    public float maxHealth;
    private float currentHealth;

    public void Lower(float damageValue)
    {
        currentHealth -= damageValue;
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }
    }

    public void Gain(float gainValue)
    {
        currentHealth += gainValue;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public bool IsZero()
    {
        return currentHealth <= 0;
    }

    public float GetHealth()
    {
        return currentHealth;
    }


}
