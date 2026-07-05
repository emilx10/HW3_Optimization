using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class ThirdPersonTopDownScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float shoulderHeight = 1.6f;
    [SerializeField] private float followDistance = 4f;
    [SerializeField] private float shoulderOffset = 0.75f;
    [SerializeField] private float cameraSmooth = 12f;
    [SerializeField] private float gravity = -18f;
    [SerializeField] private float capsuleHeight = 1.8f;
    [SerializeField] private float capsuleRadius = 0.35f;

    private GameObject capsulePlayer;
    private CharacterController capsuleController;
    private Camera playerCamera;
    private float yaw;
    private float pitch = 18f;
    private float verticalVelocity;

    public void ActivateFromFirstPerson(Transform firstPersonTransform)
    {
        EnsureCapsule(firstPersonTransform);
        PlaceCapsuleAt(firstPersonTransform);

        yaw = firstPersonTransform.eulerAngles.y;
        pitch = 18f;

        if (playerCamera == null)
        {
            playerCamera = GetComponent<Camera>();
        }

        if (playerCamera != null)
        {
            playerCamera.orthographic = false;
        }

        enabled = true;
        capsulePlayer.SetActive(true);
    }

    public void DeactivateToFirstPerson(Transform firstPersonTransform)
    {
        if (capsulePlayer != null)
        {
            Vector3 firstPersonPosition = capsulePlayer.transform.position + Vector3.up * shoulderHeight;
            firstPersonTransform.SetPositionAndRotation(firstPersonPosition, Quaternion.Euler(0f, yaw, 0f));
            capsulePlayer.SetActive(false);
        }

        enabled = false;
    }

    private void Awake()
    {
        playerCamera = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        if (capsulePlayer == null)
        {
            EnsureCapsule(transform);
            PlaceCapsuleAt(transform);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (capsuleController == null)
        {
            return;
        }

        ReadLook();
        MoveCapsule();
        FollowCapsule();
    }

    private void EnsureCapsule(Transform sourceTransform)
    {
        if (capsulePlayer == null)
        {
            capsulePlayer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsulePlayer.name = "ThirdPersonCapsulePlayer";
            capsulePlayer.tag = "Player";

            Collider capsuleCollider = capsulePlayer.GetComponent<Collider>();
            if (capsuleCollider != null)
            {
                Destroy(capsuleCollider);
            }

            capsuleController = capsulePlayer.AddComponent<CharacterController>();
        }
        else if (capsuleController == null)
        {
            capsuleController = capsulePlayer.GetComponent<CharacterController>();
            if (capsuleController == null)
            {
                capsuleController = capsulePlayer.AddComponent<CharacterController>();
            }
        }

        capsuleController.height = capsuleHeight;
        capsuleController.radius = capsuleRadius;
        capsuleController.center = new Vector3(0f, capsuleHeight * 0.5f, 0f);
        capsuleController.slopeLimit = 45f;
        capsuleController.stepOffset = 0.35f;
        capsuleController.skinWidth = 0.08f;

        capsulePlayer.SetActive(true);
    }

    private void PlaceCapsuleAt(Transform sourceTransform)
    {
        Vector3 startPosition = sourceTransform.position;
        startPosition.y = Mathf.Max(0f, startPosition.y - shoulderHeight);
        capsulePlayer.transform.position = startPosition;
        capsulePlayer.transform.rotation = Quaternion.Euler(0f, sourceTransform.eulerAngles.y, 0f);
    }

    private void ReadLook()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        Vector2 mouseDelta = mouse.delta.ReadValue();
        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -10f, 45f);
    }

    private void MoveCapsule()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        Vector2 input = Vector2.zero;

        if (keyboard.wKey.isPressed)
        {
            input.y += 1f;
        }

        if (keyboard.sKey.isPressed)
        {
            input.y -= 1f;
        }

        if (keyboard.dKey.isPressed)
        {
            input.x += 1f;
        }

        if (keyboard.aKey.isPressed)
        {
            input.x -= 1f;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        Quaternion yawRotation = Quaternion.Euler(0f, yaw, 0f);
        Vector3 move = yawRotation * new Vector3(input.x, 0f, input.y);

        if (move.sqrMagnitude > 0.001f)
        {
            capsulePlayer.transform.rotation = Quaternion.LookRotation(move, Vector3.up);
        }

        if (capsuleController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * moveSpeed;
        velocity.y = verticalVelocity;
        capsuleController.Move(velocity * Time.deltaTime);
    }

    private void FollowCapsule()
    {
        Quaternion lookRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 shoulderTarget = capsulePlayer.transform.position + Vector3.up * shoulderHeight;
        Vector3 desiredPosition = shoulderTarget
            - lookRotation * Vector3.forward * followDistance
            + lookRotation * Vector3.right * shoulderOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, cameraSmooth * Time.deltaTime);
        transform.rotation = lookRotation;
    }
}
