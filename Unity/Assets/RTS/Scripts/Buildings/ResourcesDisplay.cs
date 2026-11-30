using TMPro;
using UnityEngine;

public class ResourcesDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text resourcesText = null;

    private void Start()
    {
        if (LocalPlayer.Instance == null) return;

        UpdateText(LocalPlayer.Instance.GetResources());
        LocalPlayer.Instance.ClientOnResourcesUpdated += UpdateText;
    }

    private void OnDestroy()
    {
        if (LocalPlayer.Instance != null)
        {
            LocalPlayer.Instance.ClientOnResourcesUpdated -= UpdateText;
        }
    }

    private void UpdateText(int resources)
    {
        if (resourcesText != null) resourcesText.text = "Resources: " + resources;
    }
}
