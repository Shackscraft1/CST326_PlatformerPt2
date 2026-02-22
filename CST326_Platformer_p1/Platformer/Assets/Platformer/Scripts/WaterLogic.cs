using System;
using TMPro;
using UnityEngine;


public class WaterLogic : MonoBehaviour
{
    
    public static event EventHandler touchedWater;
    
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.TryGetComponent<OnHitLogic>(out _))
        {
            //play animation
            touchedWater?.Invoke(this, EventArgs.Empty);
           
        }
    }
}
