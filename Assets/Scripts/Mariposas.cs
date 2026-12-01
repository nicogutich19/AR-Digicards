using UnityEngine;
using System.Collections.Generic;

public class Mariposas : MonoBehaviour
{
    public List<GameObject> mariposas;

    void Start()
    {
        if (mariposas == null || mariposas.Count == 0)
        {
            Debug.LogWarning("No se han asignado mariposas en el inspector.");
            return;
        }
    }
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
}
