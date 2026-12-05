using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class ScreenshotManager : MonoBehaviour
{
    [SerializeField] private Canvas arExpCanvas;
    [SerializeField] private Canvas captureBrandCanvas;
    [SerializeField] private ShareManager shareManager;

    private bool isCapturingScreenshot = false;
    private bool wasScreenshotCaptured = false;

    private bool isPNGConversionSuccessful = false;

    private Texture2D capturedTexture;
    private int capturedTextureWidth;
    private int capturedTextureHeight;

    private byte[] capturedPNGData;
    private string capturedPNGFilePath;
    private bool isPngFileSaved = false;

    public void RequestScreenshotCapture()
    {

        if (this.arExpCanvas == null || this.captureBrandCanvas == null || this.shareManager == null)
        {
            Debug.LogError("Uno o ambos canvas o el ShareManager no han sido asignados.");
            return;
        }

        if (isCapturingScreenshot == true)
        {
            Debug.LogWarning("Captura de pantalla en progreso.");
            return;
        }


        if (isCapturingScreenshot == false)
        {
            Debug.Log("Iniciando captura de pantalla...");

            isCapturingScreenshot = true;
            wasScreenshotCaptured = false;
            isPNGConversionSuccessful = false;
            isPngFileSaved = false;

            capturedPNGData = null;
            capturedPNGFilePath = null;

            capturedTextureWidth = 0;
            capturedTextureHeight = 0;

            StartCoroutine(CaptureScreenshotRoutine());
        }
    }

    private void TextureIsCaptured()
    {
        if (capturedTexture == null)
        {
            Debug.LogError("Error al guardar la captura de pantalla. La textura capturada es nula.");
            wasScreenshotCaptured = false;
            return;
        }

        if (capturedTexture != null)
        {
            Debug.Log("La captura de pantalla se ha obtenido correctamente.");
            wasScreenshotCaptured = true;
            ReadingTextureResolution();
        }
    }

    private void ReadingTextureResolution()
    {
        capturedTextureWidth = capturedTexture.width;
        capturedTextureHeight = capturedTexture.height;
        ShowTextureResolution();
    }

    private void GettingPNGConversion()
    {
        if (capturedTexture == null)
        {
            Debug.LogError("No se puede convertir a PNG porque la textura capturada es nula.");
            return;
        }

        if (capturedTexture.isReadable == false)
        {
            Debug.LogError("La textura capturada no es legible. No se puede convertir a PNG.");
            return;
        }
        capturedPNGData = ImageConversion.EncodeToPNG(capturedTexture);
        ValidatePNGConversion();
    }

    private void ValidatePNGConversion()
    {
        if (capturedPNGData == null || capturedPNGData.Length == 0)
        {
            isPNGConversionSuccessful = false;
            Debug.LogError("Producto de conversion PNG nulo o vacío.");
            return;
        }

        isPNGConversionSuccessful = true;
        Debug.Log("La captura de pantalla se ha convertido a PNG existosamente.");
        SavePngFileTemporaryFile();
    }

    private void SavePngFileTemporaryFile()
    {
        if (isPNGConversionSuccessful == false || capturedPNGData == null || capturedPNGData.Length == 0)
        {
            Debug.LogWarning("No se ha podido guardar el archivo PNG porque la conversión no fue exitosa o los datos PNG son nulos.");
            return;
        }

        string uniqueID = Guid.NewGuid().ToString("N");
        string temporaryFileName = $"AR_Digicards_{uniqueID}.png";

        capturedPNGFilePath = Path.Combine(Application.temporaryCachePath, temporaryFileName);

        try
        {
            File.WriteAllBytes(capturedPNGFilePath, capturedPNGData);

            if (!File.Exists(capturedPNGFilePath))
            {
                isPngFileSaved = false;
                Debug.LogError("Error al guardar el archivo PNG temporalmente. El archivo no existe después de intentar guardarlo.");
                return;
            }

            FileInfo fileInfo = new FileInfo(capturedPNGFilePath);

            if (fileInfo.Length <= 0)
            {
                isPngFileSaved = false;
                Debug.LogError("Error al guardar el archivo PNG temporalmente. El archivo está vacío después de intentar guardarlo.");
                return;
            }

            isPngFileSaved = true;

            Debug.Log("El archivo PNG se ha guardado correctamente");
            Debug.Log($"Ruta del archivo PNG guardado: {capturedPNGFilePath}");
            Debug.Log($"Tamaño del archivo PNG guardado: {fileInfo.Length} bytes");
        }
        catch (Exception ex)
        {
            isPngFileSaved = false;
            Debug.LogError($"Error al guardar el archivo PNG: {ex.Message}");
        }

    }

    private void ShowTextureResolution()
    {
        if (capturedTextureWidth > 0 && capturedTextureHeight > 0)
        {
            Debug.Log($"Resolución de la captura de pantalla: {capturedTextureWidth}x{capturedTextureHeight}");
        }
        else
        {
            Debug.LogWarning("No se ha capturado ninguna textura para mostrar su resolución.");
            return;
        }
        GettingPNGConversion();
    }

    private IEnumerator CaptureScreenshotRoutine()
    {
        bool previousArExpCanvasEnabled = this.arExpCanvas.enabled;
        bool previousCaptureBrandCanvasEnabled = this.captureBrandCanvas.enabled;

        try
        {
            arExpCanvas.enabled = false;
            captureBrandCanvas.enabled = true;

            yield return new WaitForEndOfFrame();

            capturedTexture = ScreenCapture.CaptureScreenshotAsTexture();
            TextureIsCaptured();
        }

        finally
        {
            arExpCanvas.enabled = previousArExpCanvasEnabled;
            captureBrandCanvas.enabled = previousCaptureBrandCanvasEnabled;
            isCapturingScreenshot = false;

            if (capturedTexture != null)
            {
                Destroy(capturedTexture);

                capturedTexture = null;
            }

        }

        if (isPngFileSaved && !string.IsNullOrWhiteSpace(capturedPNGFilePath))
        {
            shareManager.ShareImage(capturedPNGFilePath);
        }
        else
        {
            Debug.LogWarning("No se puede compartir la imagen porque el archivo PNG no se guardó correctamente.");
        }
    }
}
