using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class UnitMoveCommand : MonoBehaviour
{
    public UnityEvent<Vector3> onMoveEvent = new();
    [SerializeField] private InputActionReference mouseRMBInput;
    [SerializeField] private InputActionReference mousePositionInput;
    [SerializeField] private LayerMask layerMask;

    private Camera playerCamera;
    private void Start()
    {
        playerCamera = GetComponent<Camera>();
    }

    private void Update()
    {
        if (mouseRMBInput.action.WasPressedThisFrame())
        {
            Vector2 mousePosition = mousePositionInput.action.ReadValue<Vector2>();
            Ray ray = playerCamera.ScreenPointToRay(mousePosition);
            RaycastHit hit;
            if(Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {
                onMoveEvent.Invoke(hit.point);
            }
        }
    }
}
