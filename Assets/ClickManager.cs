using UnityEngine;
using UnityEngine.InputSystem; 

public class ClickManager : MonoBehaviour
{
    private Camera mainCamera;
    public LayerMask targetLayer;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            DetectAndCollectObject();
        }
    }

    void DetectAndCollectObject()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, targetLayer))
        {
            GameManager.Instance.AddScore(1);
            
            // Destroy the caught object
            Destroy(hit.collider.gameObject);
        }
    }
}