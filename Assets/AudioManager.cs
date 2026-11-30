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
public struct AudioEvents //A struct that gathers all important information aboout an audioEvent
{
    public string eventName;
    public AudioType audioType;
    public EventReference eventReference;
}

[System.Serializable]
public struct EventInstances //Saves important information about active event instances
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

    private int enemiesTargetingPlayer = 0;

    private int activeEventAmount = 0;
    [SerializeField] private AudioEvents[] audioEvents; //An array of all available audio events
    private List<EventInstances> activeEvents = new List<EventInstances>(); //A list where all active events are added to keep track of them

    public static AudioManager instance;
    
    void Awake() //Makes sure the audio manager persists between scenes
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

    public void Play() //Function that plays an event specified by either an AudioTrigger or the AudioSceneSettings
    {
        foreach (EventInstances activeEvent in activeEvents)
        {
            if (activeEvent.eventName == eventName)
            {
                return; //The function does nothing if the specified event is already active, to avoid duplicates
            }
        }
        
        foreach (AudioEvents audioEvent in audioEvents)
        {
            if (audioEvent.eventName == eventName) //Searches the audio events for a specified event and starts an event instance
            {
                EventInstance eventInstance = RuntimeManager.CreateInstance(audioEvent.eventReference);
                eventInstance.start();
                if (audioEvent.audioType == AudioType.persistent) //If the event is persistent (music or ambience) it gets added to the list of active events
                { 
                    var ei = new EventInstances();
                    ei.eventName = audioEvent.eventName;
                    ei.eventInstance = eventInstance;
                    ei.eventIndex = activeEventAmount; //This number is added to keep track of where in the list the event is
                    activeEvents.Add(ei);
                    activeEventAmount++;
                }
                else if (audioEvent.audioType == AudioType.oneshot) //Releases oneshot events to avoid build up of unnecessary events
                {
                    eventInstance.release();
                }
            } 
        }
    }

    public void Stop() //Function that stops an event specified by either an AudioTrigger or the AudioSceneSettings
    {
        foreach (EventInstances activeEvent in activeEvents)//Searches the active events for a specified event and stops the event instance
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
                //The event also gets released and removed from the list of active events
                activeEvent.eventInstance.release(); 
                activeEventAmount--; 
                activeEvents.RemoveAt(activeEvent.eventIndex); 
            }
        }
    }

    public void SetParameter(string eventName,string parameterName, float value) //Sets a parameter for an event specified by the AudioTrigger or AudioSceneSettings
    {
        if (eventName == "Global" || eventName == "global")
        {
            RuntimeManager.StudioSystem.setParameterByName(parameterName, value);
        }
        else foreach (EventInstances activeEvent in activeEvents) 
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
