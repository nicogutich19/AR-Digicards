using UnityEngine;
using System.IO;

public class ShareManager : MonoBehaviour
{
    public void ShareImage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            Debug.LogError("El archivo de imagen no existe o la ruta es inválida.");
            return;
        }

        if (!File.Exists(filePath))
        {
            Debug.LogError($"El archivo de imagen no existe en la ruta: {filePath}");
            return;
        }

        FileInfo fileInfo = new FileInfo(filePath);

        if (fileInfo.Length <= 0)
        {
            Debug.LogError("El archivo de imagen está vacío.");
            return;
        }

#if UNITY_ANDROID && !UNITY_EDITOR

        try
        {
            using (AndroidJavaClass bridge = new AndroidJavaClass("com.bloomkern.ardigicards.ShareBridge"))
            {
                bridge.CallStatic("shareImage", filePath);
            }
            Debug.Log("Solicitud de compartir imagen enviada a Android.");
        }

        catch (System.Exception ex)
        {
            Debug.LogError($"Error al intentar comunicarse con ShareBridge: {ex.Message}");
        }

#else
        Debug.LogWarning("La funcion de compartir está disponible ene Android");

#endif
    }
}
