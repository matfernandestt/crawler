using UnityEngine;
using UnityEngine.InputSystem;

public class CursorLight : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    private void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector3 referencePosition = PlayerReferences.Instance.transform.position;

        float distanceFromCamera = Vector3.Dot(
            referencePosition - mainCamera.transform.position,
            mainCamera.transform.forward
        );

        Vector3 screenPosition = new Vector3(
            mousePosition.x,
            mousePosition.y,
            distanceFromCamera
        );

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        transform.position = new Vector3(
            worldPosition.x,
            worldPosition.y,
            transform.position.z
        );
    }
}