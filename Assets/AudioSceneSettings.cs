using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.Events;

public class AudioSceneSettings : MonoBehaviour
{
    [SerializeField] private GameObject audioManagerPrefab;
    [Header("These settings determine what happens on a scene load")]
    [Header("Type 'Global' as an event name to change the value of a global parameter")]
    [SerializeField] AudioTriggerStruct[] audioSceneSettings;
    
    private static AudioManager audioManager;

    private void Awake()
    {
        if (GameObject.FindWithTag("AudioManager") == null)
        {
            Instantiate(audioManagerPrefab);
        }
        GameObject audioManagerGO = GameObject.FindWithTag("AudioManager");
        audioManager = audioManagerGO.GetComponent<AudioManager>(); 

        foreach (AudioTriggerStruct audioTrigger in audioSceneSettings)
        {
            audioManager.eventName = audioTrigger.eventName;
            audioManager.parameterName = audioTrigger.eventName;
            audioTrigger.onTriggerEnter.Invoke();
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
        audioManager.parameterValue = value;
        audioManager.SetParameter(audioManager.eventName, audioManager.parameterName, audioManager.parameterValue);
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
