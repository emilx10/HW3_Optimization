using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private string heartsRootName = "Hearts";
    [SerializeField] private bool showHeartsRoot = true;

    private readonly List<Image> hearts = new();
    private PlayerHealth playerHealth;
    private int lastHealth = -1;
    private int lastMaxHealth = -1;
    private float nextHealthSearchTime;

    private void Awake()
    {
        FindHearts();
    }

    private void OnEnable()
    {
        ConnectToPlayerHealth();
        Refresh();
    }

    private void OnDisable()
    {
        DisconnectFromPlayerHealth();
    }

    private void Update()
    {
        if (playerHealth != null || Time.unscaledTime < nextHealthSearchTime)
        {
            return;
        }

        nextHealthSearchTime = Time.unscaledTime + 0.5f;
        ConnectToPlayerHealth();
    }

    private void FindHearts()
    {
        hearts.Clear();

        Transform heartsRoot = FindChildByName(transform.root, heartsRootName);
        if (heartsRoot == null)
        {
            Debug.LogWarning($"PlayerHealthUI could not find a UI object named '{heartsRootName}'.");
            return;
        }

        if (showHeartsRoot)
        {
            heartsRoot.gameObject.SetActive(true);
        }

        foreach (Image image in heartsRoot.GetComponentsInChildren<Image>(true))
        {
            if (image.gameObject.name.StartsWith("Heart"))
            {
                hearts.Add(image);
            }
        }

        hearts.Sort((a, b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
    }

    private void ConnectToPlayerHealth()
    {
        PlayerHealth foundHealth = FindFirstObjectByType<PlayerHealth>();
        if (foundHealth == null || foundHealth == playerHealth)
        {
            return;
        }

        DisconnectFromPlayerHealth();
        playerHealth = foundHealth;
        playerHealth.HealthChanged.AddListener(OnHealthChanged);
        OnHealthChanged(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void DisconnectFromPlayerHealth()
    {
        if (playerHealth != null)
        {
            playerHealth.HealthChanged.RemoveListener(OnHealthChanged);
            playerHealth = null;
        }
    }

    private void OnHealthChanged(int currentHealth, int maxHealth)
    {
        lastHealth = currentHealth;
        lastMaxHealth = maxHealth;
        Refresh();
    }

    private void Refresh()
    {
        if (playerHealth != null)
        {
            lastHealth = playerHealth.CurrentHealth;
            lastMaxHealth = playerHealth.MaxHealth;
        }

        if (lastMaxHealth <= 0)
        {
            return;
        }

        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].gameObject.SetActive(i < lastHealth);
        }
    }

    private Transform FindChildByName(Transform root, string childName)
    {
        if (root.name == childName)
        {
            return root;
        }

        foreach (Transform child in root)
        {
            Transform match = FindChildByName(child, childName);
            if (match != null)
            {
                return match;
            }
        }

        return null;
    }
}
