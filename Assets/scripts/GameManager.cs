using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;

    [SerializeField] private string playerName;

    

    [SerializeField] private int recolectadosParaGanar = 4;
    private int recolectadosActuales = 0;
    private bool juegoGanado = false;
    [SerializeField] private GameObject[] imagenesPorRecoleccion = new GameObject[4];


    [SerializeField] private float duracionCuentaAtras = 10f;

    private bool botonPararUsado = false;
    [SerializeField] private Image imagenBotonParar;
    [SerializeField] private Material materialBotonUsado;
    [SerializeField] private AudioSource audioAlPararCuentaAtras;

    public bool cuentaAtrasActiva = false;
    private Coroutine rutinaCuentaAtras;

    // variable privada y estatica del tipo GameManager
    private static GameManager _instance = null;

    public GameObject PlayerInstance { get; private set; }

    // proberty de c# estatica para acceder a la variable instance
    public static GameManager Instance
    {
        // definir lo que sucede cuando accedemos a la variable
        get
        {
            // si es la primera vez que se llama a Instance _instance sera null
            if (_instance == null)
            {
                //buscar una instamncia de GameManager, hay al menos una en la escena
                _instance = FindAnyObjectByType<GameManager>();
                if (_instance == null)
                {
                    Debug.LogError("GameManager Singleton is missing");
                }
            }

            //retornar la instancia
            return _instance;
        }
    }

    public void Awake() //antes del start
    {
        //!comprobar que no existan otras instancias, si es asi, borramos y warning
        if (Instance != this)
        {
            Debug.LogWarning("Can not exist nultiple instances of GameManager");
            Debug.LogWarning("Deleting:" + this.gameObject.name);
            Destroy(this.gameObject);
            return;
        }

        SpawnPlayer();
        DesactivarImagenesIniciales();
    }

    public void Update()
    {
    }

    public void IniciarCuentaAtras()
    {
        if (juegoGanado || cuentaAtrasActiva)
        {
            return;
        }

        cuentaAtrasActiva = true;
        Debug.Log("cuentatras");
        rutinaCuentaAtras = StartCoroutine(EjecutarCuentaAtras());
    }



    private IEnumerator EjecutarCuentaAtras()
    {
        float tiempoRestante = duracionCuentaAtras;

        while (tiempoRestante > 0f && !juegoGanado)
        {
            yield return null;
            tiempoRestante -= Time.deltaTime;
        }

        cuentaAtrasActiva = false;

        if (juegoGanado)
        {
            yield break;
        }

        SceneManager.LoadScene("lose");
    }





    public void PararCuentaAtrasUnaVez()
{
    if (botonPararUsado || !cuentaAtrasActiva || juegoGanado)
    {
        return;
    }

    botonPararUsado = true;
    cuentaAtrasActiva = false;

    if (rutinaCuentaAtras != null)
    {
        StopCoroutine(rutinaCuentaAtras);
        cuentaAtrasActiva = false;
    }

    if (imagenBotonParar != null && materialBotonUsado != null)
    {
        imagenBotonParar.material = materialBotonUsado;
    }
    if (audioAlPararCuentaAtras != null)
    {
        audioAlPararCuentaAtras.Play();
    }

    Debug.Log("Cuenta parad");
}













    public void RegistrarRecoleccion(GameObject imagenEspecifica = null)
    {
        if (juegoGanado)
        {
            return;
        }
        int indiceImagen = recolectadosActuales;
        recolectadosActuales++;

        if (imagenEspecifica != null)
        {
            imagenEspecifica.SetActive(true);
        }
        else
        {
            ActivarImagenPorIndice(indiceImagen);
        }

        if (recolectadosActuales >= recolectadosParaGanar)
        {
            juegoGanado = true;
            Debug.Log("win");
            SceneManager.LoadScene("win");
           
        }
    }

   private void ActivarImagenPorIndice(int indice)
    {
        if (imagenesPorRecoleccion == null || indice < 0 || indice >= imagenesPorRecoleccion.Length)
        {
            return;
        }

        if (imagenesPorRecoleccion[indice] != null)
        {
            imagenesPorRecoleccion[indice].SetActive(true);
        }
    }

    private void DesactivarImagenesIniciales()
    {
        if (imagenesPorRecoleccion == null)
        {
            return;
        }

        for (int i = 0; i < imagenesPorRecoleccion.Length; i++)
        {
            if (imagenesPorRecoleccion[i] != null)
            {
                imagenesPorRecoleccion[i].SetActive(false);
            }
        }
    }


    private void SpawnPlayer()
    {
        if (playerPrefab != null)
        {
            PlayerInstance = Instantiate(playerPrefab); // clonar obj
        }
        else
        {
            Debug.LogWarning("Player prefab is not assigned in the GameManager inspector.");
        }


    }

}
