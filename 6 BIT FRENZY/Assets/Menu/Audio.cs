using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio : MonoBehaviour
{

    [SerializeField] AudioSource Musicsource;
    [SerializeField] AudioSource SFXsource;
    public AudioClip Background;
    public AudioClip BTN;
    // Start is called before the first frame update
     private void Start()
    {
        Musicsource.clip=Background;
        Musicsource.Play();
    }
    public void PlaySFX(AudioClip clip)
    {
        SFXsource.PlayOneShot(clip);
    }
    
}
