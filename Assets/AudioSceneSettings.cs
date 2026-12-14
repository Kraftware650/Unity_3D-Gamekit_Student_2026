using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.Events;

[System.Serializable]
public struct AudioSettingsStruct
{
    public string eventName;
    public string parameterName;
    public UnityEvent onSceneLoad;
}
public class AudioSceneSettings : MonoBehaviour
{
    [SerializeField] private GameObject audioManagerPrefab;
    [Header("These settings determine what happens on a scene load")]
    [Header("Type 'Global' as an event name to change the value of a global parameter")]
    [SerializeField] AudioSettingsStruct[] audioSceneSettings;
    
    private static AudioManager audioManager;

    private void Awake()
    {
        if (GameObject.FindWithTag("AudioManager") == null)
        {
            Instantiate(audioManagerPrefab);
        }
        GameObject audioManagerGO = GameObject.FindWithTag("AudioManager");
        audioManager = audioManagerGO.GetComponent<AudioManager>(); 

        foreach (AudioSettingsStruct audioSettings in audioSceneSettings)
        {
            audioManager.eventName = audioSettings.eventName;
            audioManager.parameterName = audioSettings.parameterName;
            audioSettings.onSceneLoad.Invoke();
        }
            
    }
    
    public void Play()
    {
        audioManager.Play();
    }

    public void Stop()
    {
        audioManager.allowFadeOut = true;
        audioManager.Stop();
    }

    public void StopImmediate()
    {
        audioManager.allowFadeOut = false;
        audioManager.Stop();
    }

    public void SetParameterValue(float value)
    {
        audioManager.SetParameter(audioManager.eventName, audioManager.parameterName, value);
    }
    
    public void CombatEnter()
    {
        audioManager.CombatEnter();
    }

    public void CombatExit()
    {
        audioManager.CombatExit();
    }
}
