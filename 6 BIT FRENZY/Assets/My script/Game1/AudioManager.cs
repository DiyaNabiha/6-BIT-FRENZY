using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] AudioSource Musicsource;
    [SerializeField] AudioSource SFXsource;
    public AudioClip background;
    public AudioClip Carry;
    public AudioClip Flip;
    public AudioClip Jump;
    public AudioClip Die;
    public AudioClip Win;
    private void Start()
    {
        Musicsource.clip=background;
        Musicsource.Play();
    }
    public void PlaySFX(AudioClip clip)
    {
        SFXsource.PlayOneShot(clip);
    }
    
}
