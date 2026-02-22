using System;
using UnityEngine;
public class BreakBrick : MonoBehaviour
{
        
    public static event EventHandler breakBrickPoints;
    
    private void OnCollisionEnter(Collision other)
    {
        if (other.collider.TryGetComponent<OnHitLogic>(out _))
        {
            //play animation
            breakBrickPoints?.Invoke(this, EventArgs.Empty);
           Destroy(gameObject);
           
        }
    }
    
    
}
