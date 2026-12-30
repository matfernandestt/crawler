using UnityEngine;
using UnityEngine.InputSystem;

public class CursorLight : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float forwardOffset = 1.5f;
    [SerializeField] private float cameraForwardOffset = 0.2f;

    private void LateUpdate()
    {
        if (Mouse.current == null)
            return;

        Transform player = PlayerReferences.Instance.transform;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        float distanceFromCamera = Vector3.Dot(
            player.position - mainCamera.transform.position,
            mainCamera.transform.forward
        );

        Vector3 screenPosition = new Vector3(
            mousePosition.x,
            mousePosition.y,
            distanceFromCamera
        );

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        Vector3 mouseOffset = worldPosition - player.position;

        mouseOffset = Vector3.ProjectOnPlane(
            mouseOffset,
            mainCamera.transform.forward
        );

        Vector3 playerForward = Vector3.ProjectOnPlane(
            player.forward,
            mainCamera.transform.forward
        ).normalized;

        Vector3 finalPosition =
            player.position +
            mouseOffset +
            playerForward * forwardOffset +
            mainCamera.transform.forward * cameraForwardOffset;

        transform.position = finalPosition;

        transform.rotation = Quaternion.LookRotation(
            -mainCamera.transform.forward,
            mainCamera.transform.up
        );
    }
}