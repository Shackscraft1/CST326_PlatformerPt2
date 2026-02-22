using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class RayCast : MonoBehaviour
{
    [SerializeField] private Camera rayCamera;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private GameObject playerObject;
    
    
    [SerializeField] private Transform pointerSphere;
    
    private static int _totalCoins = 0;
    private static int _totalScore = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CoinBlock.CoinCollected += CoinBlockOnCoinCollected;
        WaterLogic.touchedWater +=WaterLogicOntouchedWater;
        GoalPoleLogic.finishedLevel +=GoalPoleLogicOnfinishedLevel;
        BreakBrick.breakBrickPoints +=BreakBrickOnbreakBrickPoints;
        TimeController.timerOut +=TimeControllerOntimerOut;
    }

    private void TimeControllerOntimerOut(object sender, EventArgs e)
    {
        GameOver();
    }

    private void BreakBrickOnbreakBrickPoints(object sender, EventArgs e)
    {
        AddScore();
    }

    private void GoalPoleLogicOnfinishedLevel(object sender, EventArgs e)
    {
        levelText.text = "WORLD\n 1-2";
    }

    private void WaterLogicOntouchedWater(object sender, EventArgs e)
    {
        GameOver();
    }

    private void CoinBlockOnCoinCollected(object sender, EventArgs e)
    {
        _totalCoins++;
        AddScore();
        coinText.text = "X"+ _totalCoins.ToString("D2");
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 mousePosition = Mouse.current.position.value;
        Ray screenRay = rayCamera.ScreenPointToRay(mousePosition);
        if (Physics.Raycast(screenRay, out RaycastHit screenHitInfo))
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                pointerSphere.position = screenHitInfo.point;
            }
        }
    
    
    }

    private void AddScore()
    {
        _totalScore += 100;
        scoreText.text = "MARIO\n"+ _totalScore.ToString("D6");
    }
    
    private void GameOver()
    {
        playerObject.SetActive(false);
        gameOverText.gameObject.SetActive(true);
        gameOverText.text= "GAME OVER";
    }
}
