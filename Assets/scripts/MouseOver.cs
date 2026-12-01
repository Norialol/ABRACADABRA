using UnityEngine;

public class MouseOver : MonoBehaviour
{

    public Material defaultmat;
    public Material hovermat;

   
    void OnMouseOver()
    {
        Debug.Log("Mouse is over ");
        gameObject.GetComponent<Material>();
    }

    private void OnMouseDown()
    {
        Debug.Log("Click");
    }

    // Update is called once per frame
    void OnMouseExit()
    {
        Debug.Log("Mouse is no longer over");
    }
}
