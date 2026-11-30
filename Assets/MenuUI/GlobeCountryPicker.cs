using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

[System.Serializable]
public class CountryData
{
    public string countryName;
    public Color idColor;
    public bool isPlayable = true;
    [TextArea] public string description;
    public Sprite flag;
    public AudioClip countrySelectSound;
}

[RequireComponent(typeof(AudioSource))]
public class GlobeCountryPicker : MonoBehaviour
{
    [Header("Map settings")]
    [SerializeField] private Texture2D idMapTexture;
    [SerializeField] private Material globeMaterial;
    [SerializeField] private Camera mainCamera;

    [Header("UI Selection Panel")]
    [SerializeField] private GameObject selectionPanel;
    [SerializeField] private Image countryFlagImage;
    [SerializeField] private TMP_Text countryNameText;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip defaultSelectSound;
    [SerializeField] private AudioClip deselectSound;
    [Range(0.5f, 1.5f)]
    [SerializeField] private float deselectPitch = 0.7f;
    [SerializeField] private float deselectVolume = 0.6f;

    [SerializeField] private AudioClip hoverSound;
    [Range(0f, 1f)]
    [SerializeField] private float hoverVolume = 0.5f;

    [Header("Country List")]
    [SerializeField] private List<CountryData> countries = new List<CountryData>();

    private FlatMapController flatMapController;
    private Vector2 mouseDownPos;
    private CountryData selectedCountry;
    private CountryData lastHoveredCountry;

    void Awake()
    {
        flatMapController = GetComponent<FlatMapController>();
        if (TryGetComponent<Renderer>(out var rend))
            globeMaterial = rend.material;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();

        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;

        DeselectCountry(playSound: false);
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
                lastHoveredCountry = null;
                return;
            }

            CountryData matchedCountry = FindCountryByColor(hoveredColor);

            if (matchedCountry != null && matchedCountry.isPlayable)
            {
                globeMaterial.SetColor("_HoverColor", hoveredColor);

                if (matchedCountry != lastHoveredCountry)
                {
                    lastHoveredCountry = matchedCountry;
                    if (hoverSound != null && sfxSource != null)
                    {
                        sfxSource.pitch = 1.0f;
                        sfxSource.PlayOneShot(hoverSound, hoverVolume);
                    }
                }
            }
            else
            {
                globeMaterial.SetColor("_HoverColor", Color.black);
                lastHoveredCountry = null;
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                float dragDistance = Vector2.Distance(mouseDownPos, Mouse.current.position.ReadValue());
                if (dragDistance > 6f) return;

                if (matchedCountry != null && matchedCountry.isPlayable)
                {
                    if (selectedCountry == matchedCountry)
                    {
                        DeselectCountry(playSound: true);
                    }
                    else
                    {
                        SelectCountry(matchedCountry, hoveredColor, hit.point);
                    }
                }
            }
        }
        else
        {
            globeMaterial.SetColor("_HoverColor", Color.black);
            lastHoveredCountry = null;
        }
    }

    private void SelectCountry(CountryData country, Color shaderColor, Vector3 hitPoint)
    {
        selectedCountry = country;

        if (globeMaterial != null)
            globeMaterial.SetColor("_SelectedColor", shaderColor);

        if (selectionPanel != null)
            selectionPanel.SetActive(true);

        if (countryNameText != null)
            countryNameText.text = country.countryName;

        if (countryFlagImage != null)
        {
            countryFlagImage.sprite = country.flag;
            countryFlagImage.enabled = country.flag != null;
            countryFlagImage.preserveAspect = true;
        }

        AudioClip clipToPlay = country.countrySelectSound != null ? country.countrySelectSound : defaultSelectSound;
        if (clipToPlay != null && sfxSource != null)
        {
            sfxSource.pitch = 1.0f; 
            sfxSource.PlayOneShot(clipToPlay, 1.0f);
        }

        if (flatMapController != null)
            flatMapController.FocusOnWorldPoint(hitPoint);
    }

    public void DeselectCountry(bool playSound = false)
    {
        selectedCountry = null;

        if (globeMaterial != null)
            globeMaterial.SetColor("_SelectedColor", Color.black);

        if (selectionPanel != null)
            selectionPanel.SetActive(false);

        if (playSound && deselectSound != null && sfxSource != null)
        {
            sfxSource.pitch = deselectPitch;
            sfxSource.PlayOneShot(deselectSound, deselectVolume);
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