using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health = null;
    [SerializeField] private GameObject healthBarParent = null;
    [SerializeField] private Image healthBarImg = null;

    private void Awake()
    {
        if (health == null) health = GetComponentInParent<Health>();
        if (health != null) health.OnHealthChanged += HandleHealthChanged;
    }

    private void Start()
    {
        if (health != null)
        {
            HandleHealthChanged(health.CurrentHealth, health.MaxHealth);
        }
    }

    private void OnDestroy()
    {
        if (health != null) health.OnHealthChanged -= HandleHealthChanged;
    }

    private void OnMouseEnter()
    {
        if (healthBarParent != null) healthBarParent.SetActive(true);
    }

    private void OnMouseExit()
    {
        if (healthBarParent != null) healthBarParent.SetActive(false);
    }

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        if (healthBarImg == null || maxHealth <= 0f) return;
        healthBarImg.fillAmount = currentHealth / maxHealth;
    }
}
