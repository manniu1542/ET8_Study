using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnitCommander : MonoBehaviour
{
    [SerializeField] private SelectionManager selectionManager = null;
    [SerializeField] private LayerMask commandMask = new LayerMask();

    private Camera cam;
    private readonly List<int> selectedUnitIds = new List<int>();

    private void Start()
    {
        cam = Camera.main;
        if (selectionManager == null) selectionManager = FindObjectOfType<SelectionManager>();
    }

    private void Update()
    {
        if (GameState.IsOver || Mouse.current == null) return;
        if (!Mouse.current.rightButton.wasPressedThisFrame) return;

        if (cam == null) cam = Camera.main;
        if (cam == null || selectionManager == null) return;
        if (selectionManager.GetCurrentSelectionType() != Selectable.SelectType.UNIT) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, Mathf.Infinity, commandMask)) return;

        CollectSelectedUnitIds();
        if (selectedUnitIds.Count == 0) return;

        Targetable target = hit.collider.GetComponentInParent<Targetable>();
        RTSEntity targetEntity = target != null ? target.GetOwnerEntity() : null;

        if (targetEntity != null && targetEntity.Faction == RTSFaction.Enemy)
        {
            RTSCommandBus.Submit(new AttackCommand(selectedUnitIds, targetEntity.EntityId));
        }
        else
        {
            RTSCommandBus.Submit(new MoveCommand(selectedUnitIds, hit.point));
        }
    }

    private void CollectSelectedUnitIds()
    {
        selectedUnitIds.Clear();
        foreach (Selectable selectable in selectionManager.SelectedObjects)
        {
            Unit unit = selectable as Unit;
            if (unit != null && unit.EntityId > 0) selectedUnitIds.Add(unit.EntityId);
        }
    }
}
