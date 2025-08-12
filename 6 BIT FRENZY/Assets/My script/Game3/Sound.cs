using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sound : MonoBehaviour
{

    [SerializeField] AudioSource Musicsource;
    [SerializeField] AudioSource SFXsource;
    
    public AudioClip BTN;
    public AudioClip Correct;
    // Start is called before the first frame update
    
    public void PlaySFX(AudioClip clip)
    {
        SFXsource.PlayOneShot(clip);
    }
    
}

