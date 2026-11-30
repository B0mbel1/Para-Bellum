using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FlatMapController : MonoBehaviour
{
    [Header("Camera & Map")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private bool autoDetectMapSize = true;
    [SerializeField] private Vector2 mapHalfSize = new Vector2(5f, 2.5f);

    [Header("Pan & Zoom")]
    [SerializeField] private float zoomSpeed = 0.015f;
    [SerializeField] private float minDistance = 1.0f;
    [SerializeField] private float smoothSpeed = 14f;

    [Header("Focus on Click")]
    [SerializeField] private float focusZoomDistance = 2.5f;

    private Vector3 targetCameraPos;
    private bool isDragging;
    private float mapWidth;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (autoDetectMapSize)
        {
            mapHalfSize = new Vector2(
                Mathf.Abs(transform.lossyScale.x) * 0.5f,
                Mathf.Abs(transform.lossyScale.y) * 0.5f
            );
        }

        mapWidth = mapHalfSize.x * 2f;

        CreateSideClone(-mapWidth);
        CreateSideClone(mapWidth);

        if (mainCamera != null)
        {
            float maxAllowedDist = GetMaxAllowedDistance();
            float halfHeight = maxAllowedDist * Mathf.Tan(mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float startMaxY = Mathf.Max(0f, mapHalfSize.y - halfHeight);

            targetCameraPos = new Vector3(transform.position.x, transform.position.y + startMaxY, -maxAllowedDist);
            mainCamera.transform.position = targetCameraPos;
        }
    }

    private void CreateSideClone(float offsetX)
    {
        GameObject clone = GameObject.CreatePrimitive(PrimitiveType.Quad);
        clone.name = offsetX < 0 ? "Map_Wrap_Left" : "Map_Wrap_Right";
        clone.transform.SetParent(transform, false);
        clone.transform.localPosition = new Vector3(offsetX / transform.lossyScale.x, 0f, 0f);
        clone.transform.localRotation = Quaternion.identity;
        clone.transform.localScale = Vector3.one;

        if (TryGetComponent<Renderer>(out var srcRend) && clone.TryGetComponent<Renderer>(out var dstRend))
        {
            dstRend.sharedMaterial = srcRend.material;
        }
    }

    void LateUpdate()
    {
        if (Mouse.current == null || mainCamera == null) return;

        HandleZoom();
        HandlePan();
        WrapAndClampCamera();

        // Gdy przeciągamy myszą, oś X i Y podążają 1:1 za kursorem (zero opóźnienia i zero drgań),
        // natomiast przybliżanie (Z) oraz najazd na kraj (Focus) pozostają płynnie wygładzone
        if (isDragging)
        {
            float smoothZ = Mathf.Lerp(mainCamera.transform.position.z, targetCameraPos.z, Time.deltaTime * smoothSpeed);
            mainCamera.transform.position = new Vector3(targetCameraPos.x, targetCameraPos.y, smoothZ);
        }
        else
        {
            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                targetCameraPos,
                Time.deltaTime * smoothSpeed
            );
        }
    }

    private float GetMaxAllowedDistance()
    {
        float halfFovRad = mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad;
        float tanHalfFov = Mathf.Tan(halfFovRad);

        float maxDistY = mapHalfSize.y / tanHalfFov;
        float maxDistX = mapHalfSize.x / (tanHalfFov * mainCamera.aspect);

        return Mathf.Min(maxDistX, maxDistY);
    }

    private void HandlePan()
    {
        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (Mouse.current.leftButton.wasPressedThisFrame && !pointerOverUI)
        {
            isDragging = true;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector2 pixelDelta = Mouse.current.delta.ReadValue();
            if (pixelDelta.sqrMagnitude < 0.0001f) return;

            // Przeliczamy ruch myszy w pikselach dokładnie na jednostki świata na płaszczyźnie mapy
            float dist = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
            float frustumHeight = 2f * dist * Mathf.Tan(mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float unitsPerPixel = frustumHeight / Screen.height;

            targetCameraPos.x -= pixelDelta.x * unitsPerPixel;
            targetCameraPos.y -= pixelDelta.y * unitsPerPixel;
        }
    }

    private void HandleZoom()
    {
        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        float scroll = Mouse.current.scroll.ReadValue().y;

        float maxAllowedDist = GetMaxAllowedDistance();
        float effectiveMinDist = Mathf.Min(minDistance, maxAllowedDist);

        if (Mathf.Abs(scroll) > 0.01f && !pointerOverUI)
        {
            float normalizedScroll = Mathf.Clamp(scroll, -120f, 120f);
            float currentDist = Mathf.Abs(targetCameraPos.z);
            float newDist = Mathf.Clamp(currentDist - normalizedScroll * zoomSpeed, effectiveMinDist, maxAllowedDist);
            targetCameraPos.z = -newDist;
        }
        else
        {
            float clampedDist = Mathf.Clamp(Mathf.Abs(targetCameraPos.z), effectiveMinDist, maxAllowedDist);
            targetCameraPos.z = -clampedDist;
        }
    }

    private void WrapAndClampCamera()
    {
        float centerX = transform.position.x;

        if (targetCameraPos.x > centerX + mapHalfSize.x)
        {
            targetCameraPos.x -= mapWidth;
            mainCamera.transform.position -= new Vector3(mapWidth, 0f, 0f);
        }
        else if (targetCameraPos.x < centerX - mapHalfSize.x)
        {
            targetCameraPos.x += mapWidth;
            mainCamera.transform.position += new Vector3(mapWidth, 0f, 0f);
        }

        float dist = Mathf.Abs(targetCameraPos.z);
        float halfHeight = dist * Mathf.Tan(mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float maxY = Mathf.Max(0f, mapHalfSize.y - halfHeight);

        targetCameraPos.y = Mathf.Clamp(targetCameraPos.y, transform.position.y - maxY, transform.position.y + maxY);
    }

    public void FocusOnWorldPoint(Vector3 worldPoint)
    {
        float maxAllowedDist = GetMaxAllowedDistance();
        float targetDist = Mathf.Clamp(focusZoomDistance, Mathf.Min(minDistance, maxAllowedDist), maxAllowedDist);
        targetCameraPos = new Vector3(worldPoint.x, worldPoint.y, -targetDist);
    }
}