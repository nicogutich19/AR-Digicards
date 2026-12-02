using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Mariposas : MonoBehaviour
{
    public List<GameObject> mariposas;
    float velocidad = 0.5f;
    int puntos = 0;

    public void MovimientoAleatorio()
    {
        foreach (GameObject mariposa in mariposas)
        {
            if (mariposa != null)
            {
                Vector3 nuevaPosicion = new Vector3(
                    Random.Range(-1f, 1f),
                    0f,
                    Random.Range(-1f, 1f)
                );
                mariposa.transform.position = nuevaPosicion;
                return;
            }
        }
    }
    public void AumentarPuntos()
    {
        if (puntos < 6)
        {
            puntos++;
        }
        else if (puntos >= 6)
        {
            EventOne.Instance.PuntosAlcanzados();
        }
    }
}
