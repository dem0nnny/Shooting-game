using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Gun gun;
    public float maxHealth = 15f;
    private float currentHealth;

    private Renderer enemyRenderer;

    void Start()
    {
        currentHealth = maxHealth;
        enemyRenderer = GetComponent<Renderer>();
        UpdateColor();
    }

    public void TakeDamage(float amount) // function to reducing damage after each hit is taken by enemy
    {
        currentHealth -= amount;
        Debug.Log("Enemy HP: " + currentHealth);

        UpdateColor();

        if (currentHealth <= 0)
        {
            Die();
            
        }
    }

    void UpdateColor() // this function checks how much hp has each enemy and changes its color as they taking damage
    {
        if (currentHealth <= 5)
            enemyRenderer.material.color = Color.red;
        else if (currentHealth <= 10)
            enemyRenderer.material.color = Color.yellow;
        else
            enemyRenderer.material.color = Color.white;
    }

    void Die() //kill enemy when it doesnt have hp
    {
        Manager.Instance.AddScore(1);
        Destroy(gameObject);
    }
}
