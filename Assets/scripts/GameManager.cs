using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;

    [SerializeField] private string playerName;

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

    }

    public void Update()
    {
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
