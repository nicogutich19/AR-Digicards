using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class EventOne : MonoBehaviour
{
    public static EventOne Instance;

    [Header("Objetos Interactivos")]

    public GameObject tiara;
    public GameObject pastel;
    [SerializeField] Mariposas mariposasScript;

    [Header("Objetos de la escena")]

    public GameObject flores;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Detectado()
    {
        Debug.Log("imagen detectada");
        IniciarSecuencia();
    }
    public void IniciarSecuencia()
    {
        mariposasScript.MovimientoAleatorio();
    }
    public void PuntosAlcanzados()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
