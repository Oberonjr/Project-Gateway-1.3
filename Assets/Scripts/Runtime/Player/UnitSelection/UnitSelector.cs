using System;
using System.Collections.Specialized;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Managers;

[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(UnitMoveCommand))]
public class UnitSelector : MonoBehaviour
{
    [SerializeField] private int team = 0;
    [SerializeField] private InputActionReference mouseLMBInput;
    [SerializeField] private InputActionReference mousePositionInput;
    [SerializeField] protected InputActionReference multiSelectInput;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private RectTransform selectionBox;
    [SerializeField] private float minDragDistance = 5f;

    private Camera playerCamera;
    private UnitMoveCommand unitMoveCommand;
    private Vector3 currentMouseHitPosition;
    private Vector2 currentMouseScreenPosition;
    private void Start()
    {
        playerCamera = GetComponent<Camera>();
        unitMoveCommand = GetComponent<UnitMoveCommand>();
    }

    private void Update()
    {
        if (mouseLMBInput.action.WasPressedThisFrame())
        {
            OnMouseClick();
        }
        else if (mouseLMBInput.action.IsPressed())
        {
            OnMouseDrag();
        }
        else
        {
            selectionBox.gameObject.SetActive(false);
        }
    }

    private void OnMouseClick()
    {
        currentMouseScreenPosition = mousePositionInput.action.ReadValue<Vector2>();
        Ray ray = playerCamera.ScreenPointToRay(currentMouseScreenPosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
        {
            currentMouseHitPosition = hit.point;
            if (!multiSelectInput.action.IsPressed())
            {
                OnDeselected();
            }
            else if (hit.transform.gameObject.TryGetComponent(out IUnit unit))
            {
                if (unit.IsSelected())
                {
                    Deselect(hit.transform.gameObject);
                    return;
                }
            }
            OnUnitSelected(hit.transform.gameObject);
        }
    }

    private void OnMouseDrag()
    {
        Vector2 mousePosition = mousePositionInput.action.ReadValue<Vector2>();
        if (Vector3.Distance(currentMouseScreenPosition, mousePosition) > minDragDistance)
        {
            selectionBox.gameObject.SetActive(true);
            float boxWidth = Mathf.Abs(mousePosition.x - currentMouseScreenPosition.x);
            float boxHeight = Mathf.Abs(mousePosition.y - currentMouseScreenPosition.y);
            selectionBox.sizeDelta = new Vector2(boxWidth, boxHeight);
            selectionBox.anchoredPosition = (currentMouseScreenPosition + mousePosition) / 2;
            Bounds bounds = new Bounds(selectionBox.anchoredPosition, selectionBox.sizeDelta);
            if (!multiSelectInput.action.IsPressed())
            {
                OnDeselected();
            }
            foreach (Unit unit in UnitManager.Instance.availableUnits)
            {
                if (UnitIsInSelectionBox(playerCamera.WorldToScreenPoint(unit.gameObject.transform.position), bounds))
                {
                    OnUnitSelected(unit.gameObject);
                }
                else
                {
                    unit.OnDeselected();
                }
            }
                
        }
    }

    private bool UnitIsInSelectionBox(Vector2 position, Bounds bounds)
    {
        return position.x > bounds.min.x && position.x < bounds.max.x && position.y > bounds.min.y && position.y < bounds.max.y;
    }

    private void OnUnitSelected(GameObject unit)
    {
        if (unit.TryGetComponent(out IUnit unitInterface))
        {
            if (team != unitInterface.GetTeam())
            {
                return;
            }
            unitInterface.OnSelected();
            if (unit.TryGetComponent(out UnitMovement unitMovement))
            {
                unitMoveCommand.onMoveEvent.AddListener(unitMovement.MoveOrder);
            }
        }
    }

    private void OnDeselected()
    {
        unitMoveCommand.onMoveEvent.RemoveAllListeners();
        unitMoveCommand.OnUnitDeselected();
        foreach (Unit unit in UnitManager.Instance.availableUnits)
        {
            unit.OnDeselected();
        }
    }

    private void Deselect(GameObject unit)
    {
        if (unit.TryGetComponent(out IUnit unitInterface))
        {
            if (team != unitInterface.GetTeam())
            {
                return;
            }
            unitInterface.OnDeselected();
            if (unit.TryGetComponent(out UnitMovement unitMovement))
            {
                unitMoveCommand.onMoveEvent.RemoveListener(unitMovement.MoveOrder);
            }
        }
        
    }
}
