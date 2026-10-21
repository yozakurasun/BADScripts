using UniRx;

public class ScoreModel
{ 
    private ReactiveProperty<int> _playerScore = new ReactiveProperty<int>(0);
    public IReadOnlyReactiveProperty<int> PlayerScore => _playerScore;

    private int _oldScore;
    public int OldScore => _oldScore;

    public void Initialize()
    {
        _oldScore = 0;
        _playerScore.Value = 0;
    }

    public void AddScore(int score)
    {
        _oldScore = _playerScore.Value;
        _playerScore.Value += score;
    }
}
