using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class PlayerScoreData
{
    public int PlayerIndex;
    public int Score { get; set; }
}

public class ScoreManager : SingletonMonoBehaviour<ScoreManager>
{
    [SerializeField] private List<ScorePresenter> _scorePresenters;

    protected override void Awake()
    {
        base.Awake();
        for (int i = 0; i < _scorePresenters.Count; i++)
        {
            _scorePresenters[i].Initialize(i);
        }
        DontDestroyOnLoad(gameObject);
    }

    public void Initialize()
    {
        for (int i = 0; i < _scorePresenters.Count; i++)
        {
            _scorePresenters[i].Initialize(i);
        }
    }

    /// <summary>
    /// プレイヤー毎にスコアを加算する関数
    /// </summary>
    /// <param name="playerIndex">プレイヤー番号</param>
    /// <param name="score">加算するスコア</param>
    public void AddScore(int playerIndex, int score)
    {
        _scorePresenters[playerIndex].AddScore(score);
    }

    /// <summary>
    /// 一位から順位順にプレイヤーの番号とスコアを返す関数
    /// </summary>
    /// <returns>Dictionary<プレイヤー番号, スコア></returns>
    public Dictionary<int, int> GetPlayerRanks()
    {
        Dictionary<int, int> playerRanks = new Dictionary<int, int>();
        playerRanks = 
            _scorePresenters.OrderByDescending(x => x.GetScore())
            .ToDictionary(x => x.GetPlayerIndex(), x => x.GetScore());
        return playerRanks;
    }
}
