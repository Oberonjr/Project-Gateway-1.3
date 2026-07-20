using System;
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
    [SerializeField] private GameObject moveOrderDisplay;

    private Camera playerCamera;
    private void Start()
    {
        playerCamera = GetComponent<Camera>();
        moveOrderDisplay.SetActive(false);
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
                moveOrderDisplay.transform.position = hit.point;
                moveOrderDisplay.SetActive(true);
            }
        }
    }

    public void OnUnitDeselected()
    {
        moveOrderDisplay.SetActive(false);
    }
}
