using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SoundEffect
{
    public AudioClip clip;
    [Range(0f, 1f)]
    public float volume = 1f;
}

public class AudioManager : MonoBehaviour
{
    [Header("==========Audio Sources==========")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource SFXSource;

    [Header("==========SFX==========")]
    public SoundEffect hit;
    public SoundEffect bigHit;
    public SoundEffect swing;
    public SoundEffect bigSwing;
    public SoundEffect charge;
    public SoundEffect chargeSwing;
    public SoundEffect bigChargeSwing;
    public SoundEffect dash;
    public SoundEffect jump;
    public SoundEffect runStep;
    public SoundEffect smash;
    public SoundEffect bigChargeHit;
    public SoundEffect slowMo;
    public SoundEffect tigerMode;
    public SoundEffect upperCut;
    public void PlaySFX(SoundEffect sound)
    {
        if (sound != null && sound.clip != null)
        {
            SFXSource.PlayOneShot(sound.clip, sound.volume);
        }
    }

    public void PlayStoppableSFX(SoundEffect sound){
        if (sound != null && sound.clip != null)
            {
                SFXSource.clip = sound.clip;
                SFXSource.Play();
            }
    }


    public void StopSFX(SoundEffect sound)
    {
        if (sound != null && sound.clip != null && SFXSource.clip == sound.clip)
        {
            SFXSource.Stop();
        }
    }
}
