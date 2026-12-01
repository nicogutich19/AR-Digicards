using UnityEngine;
using System.IO;
using System;

public class ShareManager : MonoBehaviour
{
    public void ShareImage(string filePath)
    {
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
        {
            Debug.LogError("El archivo de imagen no existe o la ruta es inválida.");
            return;
        }
    }
}
