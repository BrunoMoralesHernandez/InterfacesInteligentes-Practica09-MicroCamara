using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class TV : MonoBehaviour
{
    private Material tvMaterial;
    private WebCamTexture webcamTexture;
    private string savePath;

    int captureCounter = 1;

    void Start() {
        Renderer renderer = GetComponent<Renderer>();
        if (!renderer) {
            Debug.LogError(name + ": ¡Este objeto necesita un componente Renderer!");
            return;
        }
        tvMaterial = renderer.material; 

        savePath = Application.dataPath + "/Capturas/";
        if (!Directory.Exists(savePath)) {
            Directory.CreateDirectory(savePath);
        }

        WebCamDevice[] devices = WebCamTexture.devices;
        if (devices.Length > 0) {
            webcamTexture = new WebCamTexture(devices[0].name);
            Debug.Log("Cámara seleccionada: " + webcamTexture.deviceName);
        } else {
            Debug.LogError(name + ": ¡No se ha detectado ninguna cámara disponible!");
        }
    }
    
    void Update() {
        if (webcamTexture == null) {
            return;
        }

        if (Input.GetButtonDown("TVStart")) { 
            tvMaterial.mainTexture = webcamTexture;
            webcamTexture.Play(); 
        }

        if (Input.GetButtonDown("TVStop")) {
            webcamTexture.Stop(); 
        }

        if (Input.GetButtonDown("TVSnapshot")) {
            if (webcamTexture.isPlaying) {
                Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height); 
                snapshot.SetPixels(webcamTexture.GetPixels()); 
                snapshot.Apply(); 
                File.WriteAllBytes(savePath + captureCounter.ToString() + ".png", snapshot.EncodeToPNG()); 
                Debug.Log("Captura guardada en: " + savePath + captureCounter + ".png");
                captureCounter++;
            } else {
                Debug.LogWarning("Activa 'TVStart' para encender la cámara antes de tomar una captura.");
            }
        }
    }
}