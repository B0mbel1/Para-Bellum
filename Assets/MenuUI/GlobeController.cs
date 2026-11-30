using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GlobeController : MonoBehaviour
{
    [Header("Moving mouse")]
    [SerializeField] private float rotationSpeed = 0.25f;
    [SerializeField] private float damping = 6f;
    [SerializeField] private float idleSpinSpeed = 2f;

    [Header("Zoom")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float zoomSpeed = 0.003f;
    [SerializeField] private float minDistance = 2.2f;
    [SerializeField] private float maxDistance = 5.5f;

    private Vector2 rotationVelocity;
    private bool isDragging;
    private float targetZoom;

    private Quaternion targetFocusRotation;
    private bool isFocusing;

    void Start()
    {
        if (cameraTransform != null)
            targetZoom = Mathf.Abs(cameraTransform.localPosition.z);
    }

    void Update()
    {
        if (Mouse.current == null) return;

        HandleZoom();
        HandleRotation();
    }

    private void HandleRotation()
    {
        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (Mouse.current.leftButton.wasPressedThisFrame && !pointerOverUI)
        {
            isDragging = true;
            isFocusing = false;
            rotationVelocity = Vector2.zero;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            float zoomFactor = cameraTransform != null ? (targetZoom / maxDistance) : 1f;
            rotationVelocity = new Vector2(-delta.x, delta.y) * rotationSpeed * zoomFactor;
        }
        else if (isFocusing)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetFocusRotation, Time.deltaTime * 5f);
            if (Quaternion.Angle(transform.rotation, targetFocusRotation) < 0.2f)
                isFocusing = false;
            return;
        }
        else
        {
            rotationVelocity = Vector2.Lerp(rotationVelocity, Vector2.zero, Time.deltaTime * damping);

            if (rotationVelocity.magnitude < 0.01f)
                transform.Rotate(Vector3.up, -idleSpinSpeed * Time.deltaTime, Space.World);
        }

        transform.Rotate(Vector3.up, rotationVelocity.x, Space.World);
        transform.Rotate(Vector3.right, rotationVelocity.y, Space.World);
    }

    private void HandleZoom()
    {
        if (cameraTransform == null) return;

        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (Mathf.Abs(scroll) > 0.01f && !pointerOverUI)
        {
            targetZoom = Mathf.Clamp(targetZoom - scroll * zoomSpeed, minDistance, maxDistance);
        }

        Vector3 camPos = cameraTransform.localPosition;
        camPos.z = Mathf.Lerp(camPos.z, -targetZoom, Time.deltaTime * 10f);
        cameraTransform.localPosition = camPos;
    }

    public void FocusOnPoint(Vector3 localPointOnSphere)
    {
        if (cameraTransform == null) return;

        Vector3 worldDir = transform.TransformDirection(localPointOnSphere.normalized);
        Vector3 toCamera = (cameraTransform.position - transform.position).normalized;
        Quaternion deltaRot = Quaternion.FromToRotation(worldDir, toCamera);
        targetFocusRotation = deltaRot * transform.rotation;
        isFocusing = true;
        rotationVelocity = Vector2.zero;
    }
}