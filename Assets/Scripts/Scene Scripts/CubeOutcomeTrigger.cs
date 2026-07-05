using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class CubeOutcomeTrigger : MonoBehaviour
{
    [SerializeField] private CubeOutcomeType outcome = CubeOutcomeType.Empty;

    private bool used;

    public CubeOutcomeType Outcome => outcome;

    public void Configure(CubeOutcomeType newOutcome)
    {
        outcome = newOutcome;
        used = false;
        EnsureTriggerCollider();
    }

    private void Awake()
    {
        EnsureTriggerCollider();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used || outcome == CubeOutcomeType.Empty || !IsPlayer(other))
        {
            return;
        }

        used = true;
        Resolve(other.gameObject);
    }

    private void EnsureTriggerCollider()
    {
        if (TryGetComponent(out Collider zoneCollider))
        {
            zoneCollider.isTrigger = true;
            zoneCollider.enabled = true;
        }

        if (!TryGetComponent(out Rigidbody body))
        {
            body = gameObject.AddComponent<Rigidbody>();
        }

        body.isKinematic = true;
        body.useGravity = false;
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player")
            || other.GetComponent<CharacterController>() != null
            || other.GetComponentInParent<PlayerHealth>() != null;
    }

    private void Resolve(GameObject player)
    {
        switch (outcome)
        {
            case CubeOutcomeType.Doom:
                DamagePlayer(player);
                break;
            case CubeOutcomeType.Level2Light:
                PersistentSceneLoader.LoadGameplayScene("Level 2 Light");
                break;
            case CubeOutcomeType.Level2Heavy:
                PersistentSceneLoader.LoadGameplayScene("Level 2 Heavy");
                break;
        }
    }

    private void DamagePlayer(GameObject player)
    {
        PlayerHealth health = player.GetComponentInParent<PlayerHealth>();
        if (health != null)
        {
            health.LoseHealth(1);
            DisableDoomAfterUse();
            return;
        }

        player.SendMessage("LoseHealth", 1, SendMessageOptions.DontRequireReceiver);
        DisableDoomAfterUse();
        Debug.Log("Doom cube triggered. Add PlayerHealth to the player to track lives.");
    }

    private void DisableDoomAfterUse()
    {
        if (outcome != CubeOutcomeType.Doom)
        {
            return;
        }

        if (TryGetComponent(out Collider zoneCollider))
        {
            zoneCollider.enabled = false;
        }
    }

}
