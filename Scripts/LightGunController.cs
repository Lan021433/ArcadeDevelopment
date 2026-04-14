using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class LightGunController : MonoBehaviour
{
    public void OnLeftMouseEvent(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); // Convert to world coordinates
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero); // 2D Raycast

            if (hit.collider != null) // Check if we hit something
            {
                Debug.Log("Hit Object: " + hit.collider.name);

                if (hit.collider.CompareTag("Target"))
                {
                    Target script = hit.collider.gameObject.GetComponent<Target>();
                    script.F_Hit();
                    Debug.Log("You clicked on an interactable object!");
                }
            }
        }
    }
}
