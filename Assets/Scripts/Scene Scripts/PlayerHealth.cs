using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;

    public UnityEvent<int, int> HealthChanged { get; } = new();

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    private void Start()
    {
        HealthChanged.Invoke(CurrentHealth, maxHealth);
    }

    public void LoseHealth(int amount = 1)
    {
        if (amount <= 0 || CurrentHealth == 0)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        HealthChanged.Invoke(CurrentHealth, maxHealth);

        Debug.Log($"Player lost {amount} health. Current health: {CurrentHealth}/{maxHealth}");

        if (CurrentHealth == 0)
        {
            PersistentSceneLoader.LoadGameplayScene("Level 1");
        }
    }
}
