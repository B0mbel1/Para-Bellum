using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[System.Serializable]
public class CountryData
{
    public string countryName;
    public Color idColor;
    public bool isPlayable = true;
    [TextArea] public string description;
    public Sprite flag;
}

public class GlobeCountryPicker : MonoBehaviour
{
    [Header("Map settings")]
    [SerializeField] private Texture2D idMapTexture;
    [SerializeField] private Material globeMaterial;
    [SerializeField] private Camera mainCamera;

    [Header("Country List")]
    [SerializeField] private List<CountryData> countries = new List<CountryData>();

    private FlatMapController flatMapController;
    private Vector2 mouseDownPos;

    void Awake()
    {
        flatMapController = GetComponent<FlatMapController>();
        if (TryGetComponent<Renderer>(out var rend))
            globeMaterial = rend.material;
    }

    void Update()
    {
        if (Mouse.current == null || mainCamera == null || idMapTexture == null) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
            mouseDownPos = Mouse.current.position.ReadValue();

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit) && (hit.transform == transform || hit.transform.IsChildOf(transform)))
        {
            Vector2 uv = hit.textureCoord;
            int px = Mathf.Clamp(Mathf.FloorToInt(uv.x * idMapTexture.width), 0, idMapTexture.width - 1);
            int py = Mathf.Clamp(Mathf.FloorToInt(uv.y * idMapTexture.height), 0, idMapTexture.height - 1);
            Color hoveredColor = idMapTexture.GetPixel(px, py);

            if (hoveredColor.r + hoveredColor.g + hoveredColor.b < 0.015f)
            {
                globeMaterial.SetColor("_HoverColor", Color.black);
                return;
            }

            CountryData matchedCountry = FindCountryByColor(hoveredColor);

            if (matchedCountry != null && matchedCountry.isPlayable)
                globeMaterial.SetColor("_HoverColor", hoveredColor);
            else
                globeMaterial.SetColor("_HoverColor", Color.black);

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                float dragDistance = Vector2.Distance(mouseDownPos, Mouse.current.position.ReadValue());
                if (dragDistance > 6f) return;

                Color32 c32 = hoveredColor;
                Debug.Log($"Clicked pixel RGB({c32.r}, {c32.g}, {c32.b}) | Country on the list: {(matchedCountry != null ? matchedCountry.countryName : "Brak")}");

                if (matchedCountry != null && matchedCountry.isPlayable)
                {
                    globeMaterial.SetColor("_SelectedColor", hoveredColor);

                    if (flatMapController != null)
                        flatMapController.FocusOnWorldPoint(hit.point);
                }
            }
        }
        else
        {
            globeMaterial.SetColor("_HoverColor", Color.black);
        }
    }

    private CountryData FindCountryByColor(Color target)
    {
        foreach (var country in countries)
        {
            float diff = Vector3.Distance(
                new Vector3(country.idColor.r, country.idColor.g, country.idColor.b),
                new Vector3(target.r, target.g, target.b)
            );

            if (diff < 0.015f)
                return country;
        }
        return null;
    }
}