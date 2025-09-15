using UnityEngine;
using System.Collections;  

public class AudioManager : MonoBehaviour
{
    public AudioSource source;    
    public AudioClip introBgm;    
    public AudioClip normalBgm;    
    public bool skipIntro = false; 

    void Start()
    {
        if (skipIntro)
        {
            
            PlayNormal();
        }
        else
        {
          
            StartCoroutine(PlayIntroThenNormal());
        }
    }

    IEnumerator PlayIntroThenNormal()
    {
        float introLen = introBgm ? introBgm.length : 0f;

        source.clip = introBgm;
        source.loop = false;
        source.Play();

        
        yield return new WaitForSeconds(Mathf.Min(3f, introLen > 0f ? introLen : 3f));

        PlayNormal();
    }

    public void PlayNormal()
    {
        source.clip = normalBgm;
        source.loop = true;
        source.Play();
    }
}
