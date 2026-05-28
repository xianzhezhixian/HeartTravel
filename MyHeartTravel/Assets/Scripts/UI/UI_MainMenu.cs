using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class UI_MainMenu : MonoBehaviour
{
    private string sceneName = "MainScene";
    [SerializeField] private GameObject continueButton;
    [SerializeField] UI_FadeScreen fadeScreen;

    private void Start()
    {
        StartCoroutine(CheckSaveDelayed());
    }

    IEnumerator CheckSaveDelayed()
    {
        yield return null; // 等一帧，让 SaveManager 先初始化
        continueButton.SetActive(SaveManager.instance.HasSaveData());
    }
    public void ContinueGame()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(7);
        StartCoroutine(LoadSceneWithFadeEffect(1.5f, shouldLoadGame: true));
    }

    public void NewGame()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(7);
        SaveManager.instance.DeleteSaveData();
        SaveManager.instance.NewGame();
        StartCoroutine(LoadSceneWithFadeEffect(1.5f, shouldLoadGame: true));
    }
    public void ExitGame()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(7);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    IEnumerator LoadSceneWithFadeEffect(float _delay, bool shouldLoadGame)
    {
        fadeScreen.FadeOut();
        yield return new WaitForSeconds(_delay);

        // 使用异步加载
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        yield return op;
    }
}
