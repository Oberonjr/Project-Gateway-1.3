using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(UnitMoveCommand))]
public class UnitSelector : MonoBehaviour
{
    [SerializeField] private int team = 0;
    [SerializeField] private InputActionReference mouseLMBInput;
    [SerializeField] private InputActionReference mousePositionInput;
    [SerializeField] protected InputActionReference multiSelectInput;
    [SerializeField] private LayerMask layerMask;

    private Camera playerCamera;
    private UnitMoveCommand unitMoveCommand;

    private void Start()
    {
        playerCamera = GetComponent<Camera>();
        unitMoveCommand = GetComponent<UnitMoveCommand>();
    }

    private void Update()
    {
        if (mouseLMBInput.action.WasPressedThisFrame())
        {
            Vector2 mousePosition = mousePositionInput.action.ReadValue<Vector2>();
            Ray ray = playerCamera.ScreenPointToRay(mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {
                if (!multiSelectInput.action.IsPressed())
                {
                    OnDeselected();
                }
                OnUnitSelected(hit.transform.gameObject);
            }
        }
    }


    private void OnUnitSelected(GameObject unit)
    {
        if (unit.TryGetComponent<UnitMovement>(out UnitMovement unitMovement))
        {
            unitMoveCommand.onMoveEvent.AddListener(unitMovement.MoveOrder);
        }
    }

    private void OnDeselected()
    {
        unitMoveCommand.onMoveEvent.RemoveAllListeners();
    }
}
