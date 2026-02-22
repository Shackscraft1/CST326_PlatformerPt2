using System;
using UnityEngine;

public class GoalPoleLogic : MonoBehaviour
{
    public static event EventHandler finishedLevel;
    
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.TryGetComponent<OnHitLogic>(out _))
        {
            //play animation
            finishedLevel?.Invoke(this, EventArgs.Empty);
           
        }
    }
}
