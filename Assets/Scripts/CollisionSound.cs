using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionSound : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip musicToPlayClip;

    // Start is called before the first frame update
    void Start() {
        audioSource = GetComponent<AudioSource>();
        if (!audioSource)
        {
            Debug.LogError(name + ": ¡Falta añadir un componente AudioSource!");
            return;
        }

        if (!musicToPlayClip) {
            Debug.LogWarning(name + ": ¡No hay AudioClip estándar asignado en el inspector!");
        }
        if (!GetComponent<Collider>())
        {
            Debug.LogWarning(name + ": ¡No hay Collider!");
        }
    }

    void OnTriggerEnter(Collider collider) {
        if (!collider.gameObject.CompareTag("Hero")) {
            return;
        }
        if (!musicToPlayClip) {
            return;
        }
        // Si ya está sonando algo
        if (audioSource.isPlaying) {
            return;
        }
        audioSource.clip = musicToPlayClip;
        audioSource.Play();
        Debug.Log(name + ": Está sonando " + musicToPlayClip.name);
    }
}