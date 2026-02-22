using System;
using UnityEngine;

public class CoinBlock : MonoBehaviour
{
    
    
    public static event EventHandler CoinCollected;
    //create new behavior, probably another collider object
    private void OnCollisionEnter(Collision other)
    {
        if (other.collider.TryGetComponent<OnHitLogic>(out _))
        {
            
            CoinCollected?.Invoke(this, EventArgs.Empty);
            
            
        }
    }
}
