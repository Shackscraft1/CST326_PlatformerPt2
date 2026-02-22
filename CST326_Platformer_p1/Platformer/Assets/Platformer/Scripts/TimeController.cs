using System;
using TMPro;
using UnityEngine;

public class TimeController : MonoBehaviour
{
    
    public TextMeshProUGUI timeText;
    public static event EventHandler timerOut;
    
    
    float timeLeft = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GoalPoleLogic.finishedLevel +=GoalPoleLogicOnfinishedLevel;
    }

    private void GoalPoleLogicOnfinishedLevel(object sender, EventArgs e)
    {
        timeLeft = 100;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeLeft >= 0)
        {
            timeLeft -= Time.deltaTime;
        
            timeText.text = $"Time\n  {(timeLeft).ToString("F0")}" ;    
        }
        else
        {
            timerOut?.Invoke(this, EventArgs.Empty);
        }
        
    }
}
