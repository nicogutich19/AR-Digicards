using UnityEngine;
using UnityEngine.InputSystem;


public class InteractiveTouch : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;
    [SerializeField] Mariposas scriptMariposas;

    public void Update()
    {
        Touchscreen touchscreen = Touchscreen.current;

        if (touchscreen == null)
        {
            return;
        }

        Camera cameraToUse = sceneCamera != null ? sceneCamera : Camera.main;

        if (cameraToUse == null)
        {
            return;
        }

        foreach (var touch in touchscreen.touches)
        {
            if (!touch.press.wasPressedThisFrame)
            {
                continue;
            }

            Vector2 touchPosition = touch.position.ReadValue();
            Ray ray = cameraToUse.ScreenPointToRay(touchPosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject.CompareTag("Mariposa"))
                {
                    Mariposas mariposasScript = hit.collider.gameObject.GetComponentInParent<Mariposas>();
                    if (mariposasScript != null)
                    {
                        mariposasScript.AumentarPuntos();
                        hit.collider.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}
