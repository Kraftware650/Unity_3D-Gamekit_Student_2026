using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gamekit3D
{
    //use this class to simply scan & spot the player based on the parameters.
    //Used by enemies behaviours.
    [System.Serializable]
    public class TargetScanner
    {
        public float heightOffset = 0.0f;
        public float detectionRadius = 10;
        [Range(0.0f, 360.0f)]
        public float detectionAngle = 270;
        public float maxHeightDifference = 1.0f;
        public LayerMask viewBlockerLayerMask;

        public bool playerInSight = false;
        /// <summary>
        /// Check if the player is visible according to that Scanner parameter.
        /// </summary>
        /// <param name="detector">The transform from which run the detection</param>
        /// /// <param name="useHeightDifference">If the computation should comapre the height difference to the maxHeightDifference value or ignore</param>
        /// <returns>The player controller if visible, null otherwise</returns>
        public PlayerController Detect(Transform detector, bool useHeightDifference = true, string enemyType = null)
        {
            //if either the player is not spwned or they are spawning, we do not target them
            if (PlayerController.instance == null || PlayerController.instance.respawning)
                return null;

            Vector3 eyePos = detector.position + Vector3.up * heightOffset;
            Vector3 toPlayer = PlayerController.instance.transform.position - eyePos;
            Vector3 toPlayerTop = PlayerController.instance.transform.position + Vector3.up * 1.5f - eyePos;

            if (useHeightDifference && Mathf.Abs(toPlayer.y + heightOffset) > maxHeightDifference)
            { //if the target is too high or too low no need to try to reach it, just abandon pursuit
                return null;
            }

            Vector3 toPlayerFlat = toPlayer;
            toPlayerFlat.y = 0;

            if (toPlayerFlat.sqrMagnitude <= detectionRadius * detectionRadius)
            {
                if (Vector3.Dot(toPlayerFlat.normalized, detector.forward) >
                    Mathf.Cos(detectionAngle * 0.5f * Mathf.Deg2Rad))
                {

                    bool canSee = false;
                    

                    Debug.DrawRay(eyePos, toPlayer, Color.blue);
                    Debug.DrawRay(eyePos, toPlayerTop, Color.blue);

                    canSee |= !Physics.Raycast(eyePos, toPlayer.normalized, detectionRadius,
                        viewBlockerLayerMask, QueryTriggerInteraction.Ignore);

                    canSee |= !Physics.Raycast(eyePos, toPlayerTop.normalized, toPlayerTop.magnitude,
                        viewBlockerLayerMask, QueryTriggerInteraction.Ignore);

                    if (canSee)
                    {
                        if (!playerInSight && enemyType != "Boss") //Excludes the boss from ordinary combat music
                        {
                            AudioManager.instance.CombatEnter();
                            playerInSight = true;
                        }
                        return PlayerController.instance;
                    }
                    
                    
                }
            }
            
            if (playerInSight == true ) 
            {
                if (enemyType != "Chomper")//The combat music for the chomper is turned off in the chomper's WalkBalkToBase function, to account for it chasing the player after it's lost sight of them
                {
                    AudioManager.instance.CombatExit();
                    playerInSight = false;
                }
            }

            return null;
        }


#if UNITY_EDITOR

        public void EditorGizmo(Transform transform)
        {
            Color c = new Color(0, 0, 0.7f, 0.4f);

            UnityEditor.Handles.color = c;
            Vector3 rotatedForward = Quaternion.Euler(0, -detectionAngle * 0.5f, 0) * transform.forward;
            UnityEditor.Handles.DrawSolidArc(transform.position, Vector3.up, rotatedForward, detectionAngle, detectionRadius);

            Gizmos.color = new Color(1.0f, 1.0f, 0.0f, 1.0f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * heightOffset, 0.2f);
        }

#endif
    }

}