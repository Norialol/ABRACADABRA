using UnityEngine;

public class MouseOver : MonoBehaviour
{

    public Material defaultmat;
    public Material hovermat;
    public GameObject imagenAlRecolectar;
    
    public bool recollect ;

    private int movimientosObjetivo;
    private int movimientosRealizados;
    private bool completado;

    [SerializeField] private AudioSource audioAlRomperDiente;
    [SerializeField] private AudioSource audioAlSacarDiente;

    void Awake()
    {
        
        movimientosObjetivo = Random.Range(1, 4); 
        movimientosRealizados = 0;
    }
   
    void OnMouseOver()
    {
        Debug.Log("Mouse is over ");
        gameObject.GetComponent<MeshRenderer>().material = hovermat;
    }

    private void OnMouseDown()
    {
        Debug.Log("Click");
        if (audioAlRomperDiente != null)
        {
            audioAlRomperDiente.Play();
        }

        if (completado==true)
        {
            return;
        }

        transform.position += new Vector3(0f, 0.2f, 0f);
        movimientosRealizados++;

        if (movimientosRealizados >= movimientosObjetivo)
        {

            completado = true;
            if (recollect==true)
            {
                if (audioAlSacarDiente != null)
                {
                    audioAlSacarDiente.Play();
                }

                Debug.Log("Recolectada y destruida");
                GameManager.Instance.RegistrarRecoleccion(imagenAlRecolectar);
                Destroy(gameObject);
            }
            else
            {
                
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.IniciarCuentaAtras();
                }
            }

            
        }
    }

    // Update is called once per frame
    void OnMouseExit()
    {
        Debug.Log("Mouse is no longer over");
        gameObject.GetComponent<MeshRenderer>().material = defaultmat;
    }
}
