using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class BuildingButton : MonoBehaviour
{
    [SerializeField] private Building building = null;
    [SerializeField] private Image iconImage = null;
    [SerializeField] private TMP_Text priceText = null;
    [SerializeField] private LayerMask groundMask = new LayerMask();

    private Camera cam;
    private GameObject buildingPreviewInstance;
    private Renderer buildingRendererInstance;
    private BoxCollider buildingCollider;

    private void Start()
    {
        cam = Camera.main;
        if (building != null)
        {
            if (iconImage != null) iconImage.sprite = building.GetIcon();
            if (priceText != null) priceText.text = building.GetPrice().ToString();
            buildingCollider = building.GetComponent<BoxCollider>();
        }
    }

    private void Update()
    {
        if (buildingPreviewInstance == null || GameState.IsOver || Mouse.current == null) return;

        UpdateBuildingPreview();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
             if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            if (cam != null)
            {
                Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundMask))
                {
                    RTSCommandBus.Submit(new PlaceBuildingCommand(building.GetId(), hit.point));
                }
            }

            CancelPreview();
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelPreview();
        }
    }

    public void ClickSpawnPreview()
    {
        if (building == null || LocalPlayer.Instance == null) return;
        if (LocalPlayer.Instance.GetResources() < building.GetPrice()) return;

        GameObject previewTemplate = building.GetBuildingPreview();
        if (previewTemplate == null) return;

        buildingPreviewInstance = Instantiate(previewTemplate);
        buildingRendererInstance = buildingPreviewInstance.GetComponentInChildren<Renderer>();
        buildingPreviewInstance.SetActive(false);
    }

    private void UpdateBuildingPreview()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, Mathf.Infinity, groundMask)) return;

        Vector3 point = hit.point;
        buildingPreviewInstance.transform.position = new Vector3(
            Mathf.Round(point.x),
            point.y,
            Mathf.Round(point.z));

        if (!buildingPreviewInstance.activeSelf) buildingPreviewInstance.SetActive(true);

        if (buildingRendererInstance != null && LocalPlayer.Instance != null)
        {
            bool valid = LocalPlayer.Instance.CanPlaceBuilding(buildingCollider, point);
           
            buildingRendererInstance.material.SetColor("_Color", valid ? Color.green : Color.red);
        }
    }

    private void CancelPreview()
    {
        if (buildingPreviewInstance != null) Destroy(buildingPreviewInstance);
        buildingPreviewInstance = null;
        buildingRendererInstance = null;
    }
}
