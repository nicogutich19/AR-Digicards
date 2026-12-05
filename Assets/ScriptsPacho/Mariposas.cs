using UnityEngine;
using System.Collections.Generic;

public class Mariposas : MonoBehaviour
{
    public List<GameObject> mariposas;

    public float velocidad = 0.5f;
    public float distancia = 1f;

    int puntos = 0;

    public void MovimientoAleatorio()
    {
        foreach (GameObject mariposa in mariposas)
        {
            if (mariposa != null)
            {
                Vector3 nuevaPosicion = new Vector3(
                    Random.Range(-distancia, distancia),
                    mariposa.transform.position.y,
                    Random.Range(-distancia, distancia)
                );

                mariposa.transform.position = Vector3.MoveTowards(
                    mariposa.transform.position,
                    nuevaPosicion,
                    velocidad * Time.deltaTime
                );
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
