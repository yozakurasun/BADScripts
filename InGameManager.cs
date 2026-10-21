using Cysharp.Threading.Tasks;
using DG.Tweening.Core.Easing;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameManager : SingletonMonoBehaviour<InGameManager>
{
    private WaveController _waveController;
    private int _currentGameCount;

    private async void Start()
    {
        _waveController = WaveController.Instance;
        _currentGameCount = 1;
        ScoreManager.Instance.Initialize();
        await StartGame();
    }

    private async UniTask StartGame()
    {
        _waveController.ResetPlayer();
        _waveController.Initialize(4);
        InGameView.Instance.ResetWaveIcon();
        await UniTask.WaitForSeconds(1f);
        await InGameView.Instance.StartPanelAnim(_currentGameCount);
        await _waveController.StartGame();
    }

    private async UniTask EndGame()
    {
        //終了演出
        await InGameView.Instance.FinishAnim();

        //シーン遷移
        await FadeManager.Instance.FadeOut();
        await SceneManager.LoadSceneAsync("ResultScene");
        await FadeManager.Instance.FadeIn();
        FadeManager.Instance.fadeImage.gameObject.SetActive(false);
    }

    public async void NextGame()
    {
        _currentGameCount++;
        if(_currentGameCount > 3)
        {
            await EndGame();
            return;
        }

        await StartGame();
    }
}
