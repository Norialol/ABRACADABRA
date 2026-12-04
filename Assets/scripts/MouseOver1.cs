using UnityEngine;

public class MouseOver1 : MonoBehaviour
{

    public Material defaultmat;
    public Material hovermat;
    private int points1 = 0;
    private int points2 = 0;
    private int points3 = 0;
    private bool correct1 = false;
    private bool correct2 = false;
    private bool correct3 = false;
    


    


    void OnMouseOver()
    {
       
        gameObject.GetComponent<MeshRenderer>().material = hovermat;
    }

    private void OnMouseDown()
    {
        Debug.Log("Click");
        if (this.gameObject.tag == "1")
        {
            points1++;
        }
        if (this.gameObject.tag == "2")
        {
            points2++;
        }
        if (this.gameObject.tag == "3")
        {
            points3++;
        }

    }

   



    // Update is called once per frame
    void OnMouseExit()
    {
       
        gameObject.GetComponent<MeshRenderer>().material = defaultmat;
    }


    private void Update()
    {
        
        if (this.gameObject.tag == "1")
        {
            if (points1 == 3)
            {
                
                correct1 = true;
               
            }
        }
        if (this.gameObject.tag == "2")
        {
            if (points2 == 2)
            {
                
                correct2 = true;
            }
        }
        if (this.gameObject.tag == "3")
        {
            if (points3 == 5)
            {
                
                correct3 = true;
            }
        }

        if (points1>7)
        {
            points1 = 0;
        }
        if (points2 > 7)
        {
            points2 = 0;
        }
        if (points3 > 7)
        {
            points3 = 0;
        }

        

        

       
        
       
    }
}
