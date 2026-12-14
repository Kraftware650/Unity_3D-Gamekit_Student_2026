using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.Events;

[System.Serializable]
public struct AudioTriggerStruct
{
    public string eventName;
    public string parameterName;
    public UnityEvent onTriggerEnter;
    public UnityEvent onTriggerExit;
}
public class AudioTrigger : MonoBehaviour
{
    [Tooltip("Select the tag of the object you want to interact with this trigger")]
    [SerializeField] string triggerObjectTag = "Player";
    [Header("The trigger can either be used in an existing unityEvent...")]
    [Tooltip("Destroys the trigger after use")]
    [SerializeField] private bool singleUse;
    [Header("...or by connecting it to a trigger and using the built in unityEvents below")]
    [Header("Type 'Global' as an event name to change the value of a global parameter")]
    [SerializeField] AudioTriggerStruct[] audioTriggers;
    private static AudioManager audioManager;

    private void Start()
    {
        GameObject audioManagerGO = GameObject.FindWithTag("AudioManager");
        audioManager = audioManagerGO.GetComponent<AudioManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(triggerObjectTag))
        {
            foreach (AudioTriggerStruct audioTrigger in audioTriggers)
            {
                audioManager.eventName = audioTrigger.eventName;
                audioManager.parameterName = audioTrigger.parameterName;
                audioTrigger.onTriggerEnter.Invoke();
            }
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(triggerObjectTag))
        {
            foreach (AudioTriggerStruct audioTrigger in audioTriggers)
            {
                audioTrigger.onTriggerExit.Invoke();
            }
            if (singleUse)
            {
                Destroy(this);
            }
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

    public void PlayOneShot(string name)
    {
        audioManager.eventName = name;
        audioManager.Play();
    }

    public void keyCollected(string key)
    {
        audioManager.KeyCollected(key);
    }
}
