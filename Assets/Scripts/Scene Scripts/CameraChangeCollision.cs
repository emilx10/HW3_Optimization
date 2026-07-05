using UnityEngine;

[DisallowMultipleComponent]
public class CameraChangeCollision : MonoBehaviour
{
    [SerializeField] private bool triggerOnlyOnce = true;
    [SerializeField] private bool disableTriggerAfterUse = true;

    private bool used;

    private void Awake()
    {
        if (TryGetComponent(out Collider triggerCollider))
        {
            triggerCollider.isTrigger = true;
            triggerCollider.enabled = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((triggerOnlyOnce && used) || !IsPlayer(other))
        {
            return;
        }

        used = true;
        SwitchToThirdPerson(other);

        if (disableTriggerAfterUse && TryGetComponent(out Collider triggerCollider))
        {
            triggerCollider.enabled = false;
        }
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player")
            || other.GetComponent<CharacterController>() != null
            || other.GetComponentInParent<PlayerHealth>() != null
            || other.GetComponentInParent<SimpleFirstPersonController>() != null;
    }

    private void SwitchToThirdPerson(Collider playerCollider)
    {
        Camera targetCamera = playerCollider.GetComponentInParent<Camera>();
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning("CameraChangeCollision could not find the player Main Camera.");
            return;
        }

        SimpleFirstPersonController firstPerson = targetCamera.GetComponent<SimpleFirstPersonController>();
        ThirdPersonTopDownScript thirdPerson = targetCamera.GetComponent<ThirdPersonTopDownScript>();

        if (thirdPerson == null)
        {
            thirdPerson = targetCamera.gameObject.AddComponent<ThirdPersonTopDownScript>();
        }

        if (firstPerson != null)
        {
            firstPerson.enabled = false;
        }

        thirdPerson.ActivateFromFirstPerson(targetCamera.transform);
    }
}
