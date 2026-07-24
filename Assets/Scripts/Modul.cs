using UnityEngine;

public class Modul : MonoBehaviour, Damagable
{
    public float maxHealth = 100;
    public float health;
    private void Start()
    {
        health = maxHealth;
    }
    public void Death(WeaponController killer)
    {
        health = 0;
        Debug.Log($"{killer.name} kriticly damaged {gameObject.name}");
    }

    public void Heal(float healing)
    {
        health += healing;
    }

    public void Takedamage(float damage, WeaponController killer)
    {
       health -= damage;
        if(health <= 0)
        {
            Death(killer);
        }
    }
}
