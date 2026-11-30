using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectionManager : MonoBehaviour
{
    public HashSet<Selectable> SelectedObjects { get; } = new HashSet<Selectable>();

    [SerializeField] private RectTransform selectionBox = null;
    [SerializeField] private LayerMask selectionMask = new LayerMask();

    private Vector2 boxStartPos;
    private Camera cam;
    private Selectable.SelectType curSelectionType = Selectable.SelectType.UNIT;

    public Selectable.SelectType GetCurrentSelectionType() { return curSelectionType; }

    private void Start()
    {
        cam = Camera.main;
        Unit.OnDespawned += HandleUnitDespawned;
        Building.OnDespawned += HandleBuildingDespawned;
    }

    private void OnDestroy()
    {
        Unit.OnDespawned -= HandleUnitDespawned;
        Building.OnDespawned -= HandleBuildingDespawned;
    }

    private void Update()
    {
        if (GameState.IsOver) return;

        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (!Keyboard.current.shiftKey.isPressed) DeselectAll();

            boxStartPos = Mouse.current.position.ReadValue();
            if (selectionBox != null) selectionBox.gameObject.SetActive(true);
            TrySelect();
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            ReleaseSelectionBox();
        }

        if (Mouse.current.leftButton.isPressed)
        {
            UpdateSelectionBox();
        }
    }

    private void TrySelect()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, Mathf.Infinity, selectionMask)) return;

        Selectable selectable = hit.collider.GetComponentInParent<Selectable>();
        if (selectable == null || selectable.Faction != RTSFaction.Player) return;

        bool shift = Keyboard.current.shiftKey.isPressed;
        if (shift)
        {
            if (SelectedObjects.Contains(selectable))
            {
                SelectedObjects.Remove(selectable);
                selectable.Deselect();
                return;
            }
            if (selectable.GetSelectableType() != curSelectionType) return;
        }

        SelectedObjects.Add(selectable);
        selectable.Select();
        curSelectionType = selectable.GetSelectableType();
    }

    private void ReleaseSelectionBox()
    {
        if (selectionBox != null)
        {
            selectionBox.gameObject.SetActive(false);
            if (selectionBox.sizeDelta.magnitude == 0) return;
        }

        if (curSelectionType != Selectable.SelectType.UNIT)
        {
            DeselectAll();
            return;
        }

        Vector2 min = Vector2.zero;
        Vector2 max = Vector2.zero;
        if (selectionBox != null)
        {
            min = selectionBox.anchoredPosition - (selectionBox.sizeDelta / 2);
            max = selectionBox.anchoredPosition + (selectionBox.sizeDelta / 2);
        }

        List<Unit> candidates = new List<Unit>();
        if (LocalPlayer.Instance != null)
        {
            candidates.AddRange(LocalPlayer.Instance.GetAllUnits());
        }
        else
        {
            candidates.AddRange(FindObjectsOfType<Unit>());
        }

        foreach (Unit unit in candidates)
        {
            if (unit == null || unit.Faction != RTSFaction.Player || SelectedObjects.Contains(unit)) continue;

            Vector3 screenPos = cam.WorldToScreenPoint(unit.transform.position);
            if (screenPos.x > min.x && screenPos.x < max.x &&
                screenPos.y > min.y && screenPos.y < max.y)
            {
                SelectedObjects.Add(unit);
                unit.Select();
            }
        }

        curSelectionType = Selectable.SelectType.UNIT;
    }

    private void UpdateSelectionBox()
    {
        if (selectionBox == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        float width = mousePos.x - boxStartPos.x;
        float height = mousePos.y - boxStartPos.y;

        selectionBox.sizeDelta = new Vector2(Mathf.Abs(width), Mathf.Abs(height));
        selectionBox.anchoredPosition = boxStartPos + new Vector2(width / 2f, height / 2f);
    }

    public void DeselectAll()
    {
        foreach (Selectable selectable in SelectedObjects)
        {
            if (selectable != null) selectable.Deselect();
        }
        SelectedObjects.Clear();
    }

    private void HandleUnitDespawned(Unit unit)
    {
        SelectedObjects.Remove(unit);
    }

    private void HandleBuildingDespawned(Building building)
    {
        SelectedObjects.Remove(building);
    }
}
