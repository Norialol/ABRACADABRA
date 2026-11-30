using UnityEngine;
using UnityEngine.InputSystem;

public class MoveTowardsClick : MonoBehaviour
{
    [SerializeField]
    
    InputActionReference attackAction; 

    [SerializeField]
    GameObject attack;


    [SerializeField]
    float WalkSpeed = 1;

    private Vector3 targetPosition= new Vector3(0,0,0);

    void Start()
    {
        attackAction.action.performed += OnAttackAction;

    }


    void OnAttackAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, 1 << 0))
            
            {
                
                var newAttack = Instantiate(attack, transform.position, Quaternion.identity);
                newAttack.transform.position = hit.point;
                targetPosition = new Vector3(newAttack.transform.position.x, newAttack.transform.position.y, newAttack.transform.position.z);
                

                
            }
        }
        
    }

    void Update()
    {

        if (GameManager.Instance.PlayerInstance != null)
        {

            GameObject player = GameManager.Instance.PlayerInstance;

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, WalkSpeed * Time.deltaTime);


        }
    }

}
