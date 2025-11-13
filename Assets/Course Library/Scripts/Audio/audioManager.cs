using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class audioManager : MonoBehaviour
{
    public static audioManager Instance;
    public Sound[]  musicSounds, sfxSounds;
    public AudioSource musicSource, sfxSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        PlayMusic("Background");
    }

    public void PlayMusic(string name)
    {
        Sound song = Array.Find(musicSounds, x => x.name == name);
        if (song == null)
        {
            Debug.Log("Sound not found");
        }
        else
        {
            musicSource.clip = song.clip;
            musicSource.Play();
        }
    }

    public void PlaySFX(string name)
    {
        Sound sfx = Array.Find(sfxSounds, x => x.name == name);
        if (sfx == null)
        {
            Debug.Log("Sound not found");
        }
        else
        {
            sfxSource.PlayOneShot(sfx.clip);
        }
    }

     public void StopMusic()
    {
        musicSource.Stop();
    }
}
