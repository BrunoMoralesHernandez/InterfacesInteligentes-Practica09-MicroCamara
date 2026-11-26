using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recorder : MonoBehaviour
{
    private AudioSource audioSource;
    private string microphoneDevice;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (!audioSource)
        {
            Debug.LogError(name + ": ¡Falta añadir un componente AudioSource!");
            return;
        }

        if (Microphone.devices.Length > 0)
        {
            microphoneDevice = Microphone.devices[0];
            audioSource.loop = true;
            IniciarGrabacion();
        }
        else
        {
            Debug.LogError(name + ": ¡No se ha detectado ningún micrófono disponible!");
        }
    }

    void Update()
    {
        if (string.IsNullOrEmpty(microphoneDevice))
        {
            return;
        }

        // Usar GetButtonDown evita que se dispare 60 veces por segundo mientras mantienes la tecla
        if (Input.GetButtonDown("Record"))
        {
            // Si el micrófono se había detenido con RecordStop, volvemos a encenderlo
            if (!Microphone.IsRecording(microphoneDevice))
            {
                IniciarGrabacion();
            }

            if (!audioSource.isPlaying)
            {
                StartCoroutine(EsperarYReproducir());
            }
        }

        if (Input.GetButtonDown("RecordStop"))
        {
            if (Microphone.IsRecording(microphoneDevice))
            {
                audioSource.Stop();
                Microphone.End(microphoneDevice);
                Debug.Log(name + ": El micro ya no está grabando");
            }
        }
    }

    private void IniciarGrabacion()
    {
        audioSource.clip = Microphone.Start(microphoneDevice, true, 10, 44100);
        Debug.Log(name + ": El micro está grabando");
    }

    private IEnumerator EsperarYReproducir()
    {
        // Espera frame a frame sin congelar Unity hasta que haya datos de audio
        while (Microphone.GetPosition(microphoneDevice) <= 0)
        {
            if (!Microphone.IsRecording(microphoneDevice)) yield break;
            yield return null;
        }

        audioSource.Play();
        Debug.Log(name + ": Está sonando lo del micro");
    }
}