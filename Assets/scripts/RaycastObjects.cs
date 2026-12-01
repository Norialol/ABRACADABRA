using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastObjects : MonoBehaviour
{
    [SerializeField]

    InputActionReference interactAction;

   
    void Start()
    {
        interactAction.action.performed += OnInteractAction;

    }


    void OnInteractAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, 1 << 0))

            {

                
                



            }
        }

    }
}
