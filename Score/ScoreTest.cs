using System.Collections.Generic;
using UnityEngine;

public class ScoreTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ScoreManager.Instance.AddScore(0, 10);
        ScoreManager.Instance.AddScore(2, 30);
        ScoreManager.Instance.AddScore(3, 15);

        Dictionary<int, int> playerRanks = new Dictionary<int, int>();
        playerRanks = ScoreManager.Instance.GetPlayerRanks();

        foreach (var item in playerRanks)
        {
            Debug.Log($"index => {item.Key} rank => {item.Value}");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
