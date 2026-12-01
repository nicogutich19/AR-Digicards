
package com.bloomkern.ardigicards;

import android.app.Activity;
import android.content.ClipData;
import android.content.Intent;
import android.net.Uri;
import android.util.Log;

import androidx.core.content.FileProvider;

import com.unity3d.player.UnityPlayer;

import java.io.File;

public class ShareBridge {

    private static final String TAG = "ShareBridge";

    public static void shareImage(String filePath) {

        if (filePath == null || filePath.trim().isEmpty()) {
            Log.e(TAG, "La ruta de la imagen es nula o está vacía.");
            return;
        }

        final Activity activity = UnityPlayer.currentActivity;

        if (activity == null) {
            Log.e(TAG, "No se pudo obtener la actividad de Unity.");
            return;
        }

        File imageFile = new File(filePath);

        if (!imageFile.exists() || !imageFile.isFile() || imageFile.length() <= 0) {
            Log.e(TAG, "El archivo de imagen no existe o está vacío.");
            return;
        }

        try {

            Uri imageUri = FileProvider.getUriForFile(
                activity,
                activity.getPackageName() + ".fileprovider",
                imageFile
            );

            Intent shareIntent = new Intent(Intent.ACTION_SEND);

            shareIntent.setType("image/png");
            shareIntent.putExtra(Intent.EXTRA_STREAM, imageUri);

            shareIntent.setClipData(
                ClipData.newUri(
                    activity.getContentResolver(),
                    "AR Digicards image",
                    imageUri
                )
            );

            shareIntent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);

            final Intent chooser = Intent.createChooser(
                shareIntent,
                "Compartir captura de AR Digicards"
            );

            activity.runOnUiThread(new Runnable() {
                @Override
                public void run() {
                    try {
                        activity.startActivity(chooser);
                    } catch (Exception e) {
                        Log.e(TAG, "No se pudo abrir el menú para compartir.", e);
                    }
                }
            });

        } catch (Exception e) {
            Log.e(TAG, "Error al preparar la imagen para compartir.", e);
        }
    }
}
