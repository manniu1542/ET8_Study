using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100.0f;

    private float curHealth;

    public event Action OnDie;
    public event Action<float, float> OnHealthChanged;

    public float CurrentHealth { get { return curHealth; } }
    public float MaxHealth { get { return maxHealth; } }

    private void Awake()
    {
        curHealth = maxHealth;
    }

    public void Damage(float damage)
    {
        if (damage <= 0 || curHealth <= 0) return;

        curHealth = Mathf.Max(curHealth - damage, 0f);
        OnHealthChanged?.Invoke(curHealth, maxHealth);
        if (curHealth <= 0) OnDie?.Invoke();
    }

    public void Heal(float amount)
    {
        if (amount <= 0 || curHealth <= 0 || curHealth >= maxHealth) return;

        curHealth = Mathf.Min(curHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(curHealth, maxHealth);
    }
}
