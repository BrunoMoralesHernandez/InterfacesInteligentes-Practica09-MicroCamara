using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recorder : MonoBehaviour
{
    private AudioSource audioSource;
    private string microphoneDevice;

    // Start is called before the first frame update
    void Start() {
        audioSource = GetComponent<AudioSource>();
        if (!audioSource)
        {
            Debug.LogError(name + ": ¡Falta añadir un componente AudioSource!");
            return;
        }

        if (Microphone.devices.Length > 0)
        {
            microphoneDevice = Microphone.devices[0];
            audioSource.clip = Microphone.Start(microphoneDevice, true, 10, 44100);
            audioSource.loop = true;
            Debug.Log(name + ": El micro está grabando");
        }
        else
        {
            Debug.LogError(name + ": ¡No se ha detectado ningún micrófono disponible!");
        }
    }

    void Update() {
        // Si no hay micrófono, fuera
        if (string.IsNullOrEmpty(microphoneDevice)) {
            return;
        }

        if (Input.GetAxis("Record") > 0.01f) {
            while (!(Microphone.GetPosition(microphoneDevice) > 0)) { }
            audioSource.Play();
            Debug.Log(name + ": Está sonando lo del micro");
        }

        if (Input.GetAxis("RecordStop") > 0.01f) {
            audioSource.Stop();
            Microphone.End(microphoneDevice);
            Debug.Log(name + ": El micro ya no está grabando");
        }
    }
}