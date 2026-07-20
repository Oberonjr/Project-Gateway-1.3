// Credit: Ingmar van Busschbach
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class CameraController : MonoBehaviour
{
    // Inputs
    [SerializeField] private InputActionReference mousePositionInput;
    [SerializeField] private InputActionReference mouseScrollInput;
    [SerializeField] private InputActionReference cameraPanInput;

    // Settings
    [Tooltip("When you move the mouse this distance from the edge of the screen, the camera will move into that direction.")]
    [SerializeField] private int screenBorderSize = 125;
    [Tooltip("The speed at which the camera moves when the mouse goes to the edge of the screen.")]
    [SerializeField] private float moveSpeed = 7;
    [Tooltip("Gravity strength for the camera controller.")]
    [SerializeField] private float gravity = 1;
    [Tooltip("The minimum and maximum distance of the camera when scrolling.")]
    [SerializeField] private Vector2 mouseScrollBounds;
    [Tooltip("The speed at which the camera zooms in or out when scrolling.")]
    [SerializeField] private float scrollSpeed = 100;
    [Tooltip("The camera's pitch angles when zooming completely in or out.")]
    [SerializeField] private Vector2 cameraPitchAngles;
    [Tooltip("Degrees per second rotation when pressing the camera pan buttons.")]
    [SerializeField] private float cameraPanSpeed = 15;

    // Components
    private CharacterController characterController;
    private Transform cameraRotationAnchor;
    private Camera playerCamera;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        cameraRotationAnchor = transform.GetChild(0).transform;
        playerCamera = cameraRotationAnchor.GetChild(0).transform.GetComponent<Camera>();
    }
    private void Update()
    {
        // Input handling
        Vector2 mousePosition = mousePositionInput.action.ReadValue<Vector2>();
        float cameraScroll = mouseScrollInput.action.ReadValue<Vector2>().y;
        float cameraPan = cameraPanInput.action.ReadValue<Vector2>().y;

        #if UNITY_EDITOR
            //Debug.Log("Mouse position: " + mousePosition);
        #endif

        // Panning
        if (mousePosition.x < screenBorderSize)
        {
            characterController.Move(-moveSpeed * Time.deltaTime * transform.right);
        }
        else if (mousePosition.x > Screen.width - screenBorderSize)
        {
            characterController.Move(moveSpeed * Time.deltaTime * transform.right);
        }
        if (mousePosition.y < screenBorderSize)
        {
            characterController.Move(-moveSpeed * Time.deltaTime * transform.forward);
        }
        else if (mousePosition.y > Screen.height - screenBorderSize)
        {
            characterController.Move(moveSpeed * Time.deltaTime * transform.forward); 
        }
        
        // Gravity
        characterController.Move(-gravity * Time.deltaTime * transform.up);

        // Camera zoom scrolling
        playerCamera.transform.localPosition = new Vector3(
            playerCamera.transform.localPosition.x,
            playerCamera.transform.localPosition.y,
            MathfExtension.Clamp(playerCamera.transform.localPosition.z + cameraScroll * scrollSpeed * Time.deltaTime, mouseScrollBounds)
            );

        // Camera pitch
        cameraRotationAnchor.rotation = Quaternion.Euler(
            MathfExtension.Remap(playerCamera.transform.localPosition.z, mouseScrollBounds, cameraPitchAngles),
            cameraRotationAnchor.rotation.eulerAngles.y,
            cameraRotationAnchor.rotation.eulerAngles.z
            );

        // Camera pan
        transform.rotation = Quaternion.Euler(
            0,
            transform.rotation.eulerAngles.y + cameraPan * cameraPanSpeed * Time.deltaTime,
            0
            );
    }
}