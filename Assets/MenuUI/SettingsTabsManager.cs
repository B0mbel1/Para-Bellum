using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsTabsManager : MonoBehaviour
{
    [System.Serializable]
    public class SettingsTab
    {
        public string tabName;
        public Button tabButton;
        public GameObject contentPanel;
    }

    [Header("Tabs Configuration")]
    [SerializeField] private List<SettingsTab> tabs = new List<SettingsTab>();

    [Header("Visual Highlight")]
    [SerializeField] private Color activeTabColor = Color.white;
    [SerializeField] private Color inactiveTabColor = new Color(0.7f, 0.7f, 0.7f, 1f);

    void Start()
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            int index = i; 
            if (tabs[index].tabButton != null)
            {
                tabs[index].tabButton.onClick.AddListener(() => SelectTab(index));
            }
        }

        if (tabs.Count > 0)
            SelectTab(0);
    }

    public void SelectTab(int tabIndex)
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            bool isSelected = (i == tabIndex);

            if (tabs[i].contentPanel != null)
                tabs[i].contentPanel.SetActive(isSelected);

            // Podświetlenie aktywnej zakładki
            if (tabs[i].tabButton != null && tabs[i].tabButton.targetGraphic != null)
                tabs[i].tabButton.targetGraphic.color = isSelected ? activeTabColor : inactiveTabColor;
        }
    }
}