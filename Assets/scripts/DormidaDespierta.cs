using UnityEngine;
using UnityEngine.UI;

public class DormidaDespierta : MonoBehaviour
{

    [SerializeField] private Material materialDormida;
    [SerializeField] private Material materialDespierta;
    [SerializeField] private AudioSource audioDespierta;

    private Image imagen;
    private void Awake()
    {
        imagen = GetComponent<Image>();
        if (audioDespierta != null)
        {
            audioDespierta.loop = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.cuentaAtrasActiva == true)
        {
            imagen.material = materialDespierta;
            if (audioDespierta != null && !audioDespierta.isPlaying)
            {
                audioDespierta.Play();
            }
        }
        else
        {
            imagen.material = materialDormida;
            if (audioDespierta != null && audioDespierta.isPlaying)
            {
                audioDespierta.Stop();
            }
        }
    }
}
