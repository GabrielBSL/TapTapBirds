using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private List<Sound> sounds = new List<Sound>();

    private Dictionary<string, AudioSource> _soundDict = new Dictionary<string, AudioSource>();

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (var sound in sounds)
        {
            sound.Source = gameObject.AddComponent<AudioSource>();

            sound.Source.clip = sound.Clip;
            sound.Source.volume = sound.volume;

            _soundDict.Add(sound.Name, sound.Source);
        }
    }

    public void PlayClip(string clipName)
    {
        _soundDict[clipName].Stop();
        _soundDict[clipName].Play();
    }
}
