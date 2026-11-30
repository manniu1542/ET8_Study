using System;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class UnitSpawner : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Unit unitPrefab = null;
    [SerializeField] private Transform gatherPoint = null;
    [SerializeField] private Health health = null;
    [SerializeField] private TMP_Text remainingUnitsText = null;
    [SerializeField] private Image unitProgressImage = null;
    [SerializeField] private int maxUnitQueue = 5;
    [SerializeField] private float spawnMoveRange = 7f;
    [SerializeField] private float unitSpawnDuration = 5f;
    [SerializeField] private Building building = null;
    [SerializeField] private LayerMask groundMask = 0;

    private int queuedUnits;
    private float unitTimer;
    private float progressImageVelocity;
    private int spawnSequence;
    private Camera cam;
    private RTSEntity ownerEntity;

    private void Start()
    {
        cam = Camera.main;
        ownerEntity = GetComponentInParent<RTSEntity>();
        if (health != null) health.OnDie += HandleDie;
        UpdateQueueText();
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDie -= HandleDie;
    }

    private void Update()
    {
        if (GameState.IsOver) return;

        ProduceUnits();
        UpdateTimerDisplay();

        if (building != null && building.GetIsSelected())
        {
            GatherPointInput();
        }
    }

    public void RequestUnit()
    {
        if (GameState.IsOver || queuedUnits >= maxUnitQueue) return;
        if (unitPrefab == null || LocalPlayer.Instance == null) return;

        int price = unitPrefab.GetPrice();
        if (LocalPlayer.Instance.GetResources() < price) return;

        LocalPlayer.Instance.SetResources(LocalPlayer.Instance.GetResources() - price);
        queuedUnits++;
        UpdateQueueText();
    }

    private void ProduceUnits()
    {
        if (queuedUnits == 0 || unitPrefab == null || gatherPoint == null) return;

        unitTimer += Time.deltaTime;
        if (unitTimer < unitSpawnDuration) return;

        Vector3 direction = gatherPoint.position - transform.position;
        if (direction.sqrMagnitude > 0.0001f) direction.Normalize();
        Vector3 position = transform.position + direction * 2f;
        position.y = 0;
        GameObject unitInstance = Instantiate(
            unitPrefab.gameObject,
            position,
            gatherPoint.rotation);

        RTSEntity unitEntity = unitInstance.GetComponent<RTSEntity>();
        if (unitEntity != null && ownerEntity != null)
        {
            unitEntity.SetFaction(ownerEntity.Faction);
        }

        int seed = (ownerEntity != null ? ownerEntity.EntityId : 1) * 397 + spawnSequence++;
        Vector3 spawnOffset = DeterministicCircleOffset(seed, spawnMoveRange);
        spawnOffset.y = gatherPoint.position.y;

        UnitMovement unitMovement = unitInstance.GetComponent<UnitMovement>();
        if (unitMovement != null)
        {
            unitMovement.MoveTo(gatherPoint.position + spawnOffset);
        }

        queuedUnits--;
        unitTimer = 0f;
        UpdateQueueText();
    }

    private static Vector3 DeterministicCircleOffset(int seed, float radius)
    {
        if (radius <= 0f) return Vector3.zero;

        System.Random random = new System.Random(seed);
        double angle = random.NextDouble() * Math.PI * 2.0;
        double distance = random.NextDouble() * radius;
        return new Vector3(
            (float)(Math.Cos(angle) * distance),
            0f,
            (float)(Math.Sin(angle) * distance));
    }

    private void GatherPointInput()
    {
        if (Mouse.current == null || !Mouse.current.rightButton.wasPressedThisFrame) return;
        if (cam == null) cam = Camera.main;
        if (cam == null || gatherPoint == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundMask))
        {
            Vector3 pos = hit.point;
            pos.y = gatherPoint.position.y;
            gatherPoint.position = pos;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (building == null || !building.GetIsSelected()) return;

        if (ownerEntity != null && ownerEntity.EntityId > 0)
        {
            RTSCommandBus.Submit(new TrainUnitCommand(ownerEntity.EntityId));
        }
        else
        {
            RequestUnit();
        }
    }

    private void UpdateTimerDisplay()
    {
        if (unitProgressImage == null || unitSpawnDuration <= 0f) return;

        float progress = unitTimer / unitSpawnDuration;
        if (progress < unitProgressImage.fillAmount)
        {
            unitProgressImage.fillAmount = progress;
        }
        else
        {
            unitProgressImage.fillAmount = Mathf.SmoothDamp(
                unitProgressImage.fillAmount,
                progress,
                ref progressImageVelocity,
                0.1f);
        }
    }

    private void UpdateQueueText()
    {
        if (remainingUnitsText != null) remainingUnitsText.text = queuedUnits.ToString();
    }

    private void HandleDie()
    {
        Destroy(gameObject);
    }
}
