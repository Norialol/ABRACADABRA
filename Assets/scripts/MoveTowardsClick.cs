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

    [SerializeField]
    float groundY = 0f;

    private Vector3 targetPosition = new Vector3(0, -1, 0);
    private float fixedY;

    void Start()
    {
       fixedY = transform.position.y;
        targetPosition = new Vector3(transform.position.x, fixedY, transform.position.z);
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
                targetPosition = new Vector3(newAttack.transform.position.x, fixedY, newAttack.transform.position.z);
                Destroy(newAttack);
                if (hit.collider.tag == "cubo1")
                {
                    targetPosition = new Vector3(-1.35f, fixedY, -1.03f);
                    Destroy(newAttack);
                }

                if (targetPosition != transform.position)
                {
                    transform.LookAt(targetPosition);
                }
                

                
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
