using Cysharp.Threading.Tasks;
using LitMotion;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class InGameView : SingletonMonoBehaviour<InGameView>
{
    [Header("StartPanelAnimGroup")]
    [SerializeField] private RectTransform _startPanelRect;
    [SerializeField] private TextMeshProUGUI _gameCountText;
    [SerializeField] private float _startAnimDuration;

    [Header("PlayerTurnAnimGroup")]
    [SerializeField] private CanvasGroup _playerTurnGroup;
    [SerializeField] private RectTransform _playerTurnPanelRect;
    [SerializeField] private RectMask2D _playerTurnTextMask;
    [SerializeField] private TextMeshProUGUI _playerTurnPanelText;
    [SerializeField] private float _turnAnimDuration;


    [Header("WaveIconGroup")]
    [SerializeField] private List<CanvasGroup> _waveIcons;

    void Start()
    {
        foreach (var item in _waveIcons)
        {
            item.alpha = 0f;
        }
    }

    public async UniTask StartPanelAnim(int gameIndex)
    {
        _gameCountText.text = $"{gameIndex}ゲーム目";

        Vector2 startPos = _startPanelRect.localPosition;
        await MoveAnim(startPos, Vector2.zero, _startAnimDuration, _startPanelRect, Ease.OutBack);
        await UniTask.WaitForSeconds(1f);
        await MoveAnim(Vector2.zero, startPos, _startAnimDuration, _startPanelRect, Ease.InBack);
    }

    public async UniTask PlayerTurnAnim(int playerIndex)
    {
        _playerTurnPanelText.text = $"プレイヤー{playerIndex + 1}のターン";
        _playerTurnTextMask.padding = Vector4.zero;
        List<UniTask> tasks = new List<UniTask>();
        tasks.Add(FadeAnim(0, 1, 0.1f, _playerTurnGroup, Ease.Linear));
        tasks.Add(ChangeSizeAnim(new Vector2(0, 1), Vector2.one, _turnAnimDuration / 2, _playerTurnPanelRect, Ease.Linear));
        tasks.Add(ChangeSizeAnim(Vector2.zero, Vector2.one, _turnAnimDuration, _playerTurnPanelText.rectTransform, Ease.OutBack));

        await UniTask.WhenAll(tasks);
        await UniTask.WaitForSeconds(1f);

        tasks = new List<UniTask>();
        tasks.Add(ChangeSizeAnim(Vector2.one, new Vector2(1, 0), _turnAnimDuration, _playerTurnPanelRect, Ease.Linear));
        tasks.Add(ChangeMaskPaddingAnim(Vector4.zero, new Vector4(0, 75, 0, 75), _turnAnimDuration, _playerTurnTextMask, Ease.Linear));
        UniTask.WhenAll(tasks).Forget();
        await UniTask.WaitForSeconds(_turnAnimDuration / 2);
        await FadeAnim(1, 0, _turnAnimDuration / 2, _playerTurnGroup, Ease.Linear);
    }

    public async UniTask FinishAnim()
    {
        _gameCountText.text = $"終了！";

        Vector2 startPos = _startPanelRect.localPosition;
        await MoveAnim(startPos, Vector2.zero, _startAnimDuration, _startPanelRect, Ease.OutBack);
        await UniTask.WaitForSeconds(1f);
    }

    public void SetWaveIcon(int waveCount)
    {
        _waveIcons[waveCount].alpha = 1;
    }

    public void ResetWaveIcon()
    {
        foreach (var icon in _waveIcons)
        {
            icon.alpha = 0;
        }
    }

    #region Animation
    private async UniTask MoveAnim(Vector2 start, Vector2 end, float duration, RectTransform target, Ease ease)
    {
        await LMotion.Create(start, end, duration)
            .WithEase(ease)
            .Bind(vector =>
            {
                target.localPosition = new Vector2(vector.x, vector.y);
            }).ToUniTask();
        target.localPosition = end;
    }

    private async UniTask ChangeSizeAnim(Vector2 start, Vector2 end, float duration, RectTransform target, Ease ease)
    {
        await LMotion.Create(start, end, duration)
            .WithEase(ease)
            .Bind(size =>
            {
                target.localScale = size;
            }).ToUniTask();
        target.localScale = end;
    }

    private async UniTask FadeAnim(float start, float end, float duration, CanvasGroup target, Ease ease)
    {
        await LMotion.Create(start, end, duration)
            .WithEase(ease)
            .Bind(alpha =>
            {
                target.alpha = alpha;
            }).ToUniTask();
        target.alpha = end;
    }

    private async UniTask ChangeMaskPaddingAnim(Vector4 start, Vector4 end, float duration, RectMask2D mask, Ease ease)
    {
        await LMotion.Create(start, end, duration)
            .WithEase(ease)
            .Bind(padding =>
            {
                mask.padding = padding;
            }).ToUniTask();
        mask.padding = end;
    }
    #endregion
}
