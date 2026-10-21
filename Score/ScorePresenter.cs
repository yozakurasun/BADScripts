using UnityEngine;
using UniRx;

public class ScorePresenter : MonoBehaviour
{
    private ScoreModel _scoreModel;
    [SerializeField] private ScoreView _scoreView;
    private int _playerIndex;

    public void Initialize(int playerIndex)
    {
        _scoreModel = new ScoreModel();

        _scoreModel.Initialize();
        _scoreView.Initialize(playerIndex);
        _playerIndex = playerIndex;

        _scoreModel.PlayerScore.Subscribe(score =>
        {
            _scoreView.UpdateScoreView(_scoreModel.OldScore, score);
        });
    }

    public void AddScore(int score)
    {
        _scoreModel.AddScore(score);
    }

    public int GetScore()
    {
        return _scoreModel.PlayerScore.Value;
    }

    public int GetPlayerIndex() 
    { 
        return _playerIndex;
    }
}
