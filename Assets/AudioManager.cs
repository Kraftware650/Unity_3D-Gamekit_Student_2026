using System;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using NUnit.Framework;

public enum AudioType
{
    persistent,
    oneshot
}

[System.Serializable]
public struct AudioEvents
{
    public string eventName;
    public AudioType audioType;
    public EventReference eventReference;
}

[System.Serializable]
public struct EventInstances
{
    public string eventName;
    public EventInstance eventInstance;
    public int eventIndex;
}

public class AudioManager : MonoBehaviour
{
    [HideInInspector] public string eventName;
    [HideInInspector] public bool allowFadeOut;
    [HideInInspector] public string parameterName;
    [HideInInspector] public float parameterValue;

    [HideInInspector] public int enemiesTargetingPlayer = 0;

    private int activeEventAmount = 0;
    [SerializeField] private AudioEvents[] audioEvents;
    private List<EventInstances> activeEvents = new List<EventInstances>();

    public static AudioManager instance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if ((instance != null) && (instance != this))
        {
            Destroy(gameObject);
        } 
        else if ((instance == null) && (instance = this))
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    public void Play()
    {
        foreach (EventInstances activeEvent in activeEvents)
        {
            if (activeEvent.eventName == eventName)
            {
                return;
            }
        }
        
        foreach (AudioEvents audioEvent in audioEvents)
        {
            if (audioEvent.eventName == eventName)
            {
                EventInstance eventInstance = RuntimeManager.CreateInstance(audioEvent.eventReference);
                eventInstance.start();
                if (audioEvent.audioType == AudioType.persistent)
                {
                    var ei = new EventInstances();
                    ei.eventName = audioEvent.eventName;
                    ei.eventInstance = eventInstance;
                    ei.eventIndex = activeEventAmount;
                    activeEvents.Add(ei);
                    activeEventAmount++;
                }
                else if (audioEvent.audioType == AudioType.oneshot)
                {
                    eventInstance.release();
                }
            } 
        }
    }

    public void Stop()
    {
        foreach (EventInstances activeEvent in activeEvents)
        {
            if (activeEvent.eventName == eventName)
            {
                if (allowFadeOut)
                {
                    activeEvent.eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                }
                else
                {
                    activeEvent.eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                }
                activeEvent.eventInstance.release();
                activeEventAmount--;
                activeEvents.RemoveAt(activeEvent.eventIndex); ;
            }
        }
    }

    public void SetParameter(string eventName,string parameterName, float value)
    {
        foreach (EventInstances activeEvent in activeEvents) 
        {
            if (activeEvent.eventName == eventName)
            {
                activeEvent.eventInstance.setParameterByName(parameterName, value);
            }
        }
    }

    public void CombatEnter()
    {
        enemiesTargetingPlayer++;
        RuntimeManager.StudioSystem.setParameterByName("Combat", 1);
    }

    public void CombatExit()
    {
        enemiesTargetingPlayer--;
        if (enemiesTargetingPlayer < 1)
        {
            RuntimeManager.StudioSystem.setParameterByName("Combat", 0);
        }
    }
    
}
