using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class BossSound : MonoBehaviour
{
    private AudioSource source;

    [SerializeField] protected AudioClip[] clips;
    [SerializeField] protected float timeBetweenSoundEffects;
    private float nextSoundEffectTime;

    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    void Update()
    {
        if(Time.time >= nextSoundEffectTime)
        {
            source = GetComponent<AudioSource>();
            int randomNumber = Random.Range(0, clips.Length);
            source.clip = clips[randomNumber];
            source.volume = 0.2f;
            source.Play();
            nextSoundEffectTime = Time.time + timeBetweenSoundEffects;
        }
        
    }
}
