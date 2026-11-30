using UnityEngine;
using UnityEngine.Events;

public class Selectable : RTSEntity
{
    public enum SelectType
    {
        UNIT,
        BUILDING
    }

    [SerializeField] protected UnityEvent onSelected = null;
    [SerializeField] protected UnityEvent onDeselected = null;
    [SerializeField] protected SelectType selectableType = SelectType.UNIT;

    private bool isSelected;

    public SelectType GetSelectableType()
    {
        return selectableType;
    }

    public bool GetIsSelected()
    {
        return isSelected;
    }

    private void Start()
    {
        isSelected = false;
    }

    public void Select()
    {
        if (Faction != RTSFaction.Player || isSelected) return;
        isSelected = true;
        onSelected?.Invoke();
    }

    public void Deselect()
    {
        if (!isSelected) return;
        isSelected = false;
        onDeselected?.Invoke();
    }
}
