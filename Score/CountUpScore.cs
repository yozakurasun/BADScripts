using Cysharp.Threading.Tasks;
using LitMotion;
using System.Collections.Generic;
using UnityEngine;

public class CountUpScore
{
    [SerializeField] private List<RectTransform> _scoreDigitRects = new List<RectTransform>();
    [SerializeField] private float _scoreHeight;
    [SerializeField] private float _scoreMoveDuration;

    public async UniTask CountUp(int oldScore, int newScore)
    {
        List<int> digits = GetDigit(oldScore, newScore);
        await CountUpAnim(digits);
    }

    private async UniTask CountUpAnim(List<int> digits)
    {
        List<UniTask> tasks = new List<UniTask>();
        for(int i = 0; i < digits.Count; i++)
        {
            tasks.Add(
                LMotion.Create(_scoreDigitRects[i].localPosition.y, digits[i] * _scoreHeight, _scoreMoveDuration)
                .WithEase(Ease.OutCubic)
                .Bind(posY =>
                {
                    _scoreDigitRects[i].localPosition = new Vector2(_scoreDigitRects[i].localPosition.x, posY);
                }).ToUniTask());
        }
        await UniTask.WhenAll(tasks);
    }


    /// <summary>
    /// スコアの変化値を桁ごとに取得する関数
    /// </summary>
    /// <param name="oldScore"></param>
    /// <param name="newScore"></param>
    /// <returns></returns>
    private List<int> GetDigit(int oldScore, int newScore)
    {
        List<int> digits = new List<int>(_scoreDigitRects.Count);
        int value = newScore;

        if (newScore >= 1 * _scoreDigitRects.Count)
        {
            Debug.LogWarning($"スコアが表示上限を超えています");
            return digits;
        }
        
        for (int i = 0; i < _scoreDigitRects.Count; i++)
        {
            int weight = (int)Mathf.Pow(10, i);

            int oldScoreDigit = (oldScore / weight) % 10;
            int newScoreDigit = (newScore / weight) % 10;

            digits[i] = newScoreDigit - oldScoreDigit;
        }
        return digits;
    }
}
