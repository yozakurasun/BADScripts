using Cysharp.Threading.Tasks;
using LitMotion;
using System;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class ScoreView : MonoBehaviour
{
    [Serializable]
    public class TextGroup
    {
        public CanvasGroup CanvasGroup;
        public TextMeshProUGUI TMPText;
        public RectTransform RectTransform;
    }

    [SerializeField] private TextMeshProUGUI _playerIndexText;
    
    [SerializeField] private TextGroup _scoreText;
    [SerializeField] private TextGroup _scoreUpText;

    #region AnimValue
    [SerializeField] private Vector3 _scoreUpTextDefaultPos;
    [SerializeField] private float _scoreUpMoveDuration;

    [SerializeField] private float _scoreTextAnimDuration;
    #endregion

    public void Initialize(int playerIndex)
    {
        _scoreUpText.CanvasGroup.alpha = 0;
        _playerIndexText.text = $"P{playerIndex + 1}";
        _scoreText.TMPText.text = $"0";
    }

    public async void UpdateScoreView(int oldScore, int currentScore)
    {
        if(oldScore == currentScore) return;
        await ScoreUpAnim(oldScore, currentScore);
    }

    private async UniTask ScoreUpAnim(int oldScore, int currentScore)
    {
        int scoreUp = currentScore - oldScore;

        //スコアの上昇値がスコアのテキストに上がっていくアニメーション
        _scoreUpText.RectTransform.localPosition = _scoreUpTextDefaultPos;
        _scoreUpText.TMPText.text = $"+{scoreUp}";
        _scoreUpText.CanvasGroup.alpha = 1f;
        await UniTask.WaitForSeconds(1f);
        await MoveAnim(_scoreUpTextDefaultPos, _scoreText.RectTransform.localPosition, _scoreUpMoveDuration, _scoreUpText.RectTransform, Ease.InBack);
        _scoreUpText.CanvasGroup.alpha = 0;
        SoundService.Instance.PlaySE(SEType.ScoreUp);

        //スコアが上昇するアニメーション
        await ScoreUpAnim(oldScore, currentScore, _scoreTextAnimDuration, _scoreText.TMPText, Ease.Linear);
    }

    #region Animation
    private async UniTask MoveAnim(Vector2 start, Vector2 end, float duration, RectTransform target, Ease ease)
    {
        await LMotion.Create(start, end, duration)
            .WithEase(ease)
            .Bind(vector =>
            {
                target.anchoredPosition = new Vector2(vector.x, vector.y);
            }).ToUniTask();
        target.anchoredPosition = end;
    }

    private async UniTask ScoreUpAnim(int oldScore, int currentScore, float duration, TextMeshProUGUI scoreText, Ease ease)
    {
        await LMotion.Create(oldScore, currentScore, duration)
            .WithEase(ease)
            .Bind(value =>
            {
                scoreText.text = $"{value}";
            }).ToUniTask();
        scoreText.text = $"{currentScore}";
    }
    #endregion
}
