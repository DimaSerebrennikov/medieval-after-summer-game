using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TypeSoundScript : MonoBehaviour
{
    [SerializeField] GameObject typeSound;
    public static AudioSource typeSoundAS;
    void Start()
    {
        typeSoundAS = typeSound.GetComponent<AudioSource>();
    }
    public static void PlayTypeSound()
    {
        typeSoundAS.Play();
    }
}
