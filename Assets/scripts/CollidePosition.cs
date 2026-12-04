using UnityEngine;

public class collidePosition : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        //Debug.Log("lol");
       if (other.gameObject == GameManager.Instance.PlayerInstance)
        {

            //Debug.Log("lol");
            Destroy(this.gameObject);

          
        }
    }


}
