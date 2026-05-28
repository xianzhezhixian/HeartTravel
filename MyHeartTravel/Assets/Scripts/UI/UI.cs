using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour,ISaveManager
{
    [Header("结束页面")]
    [SerializeField] private UI_FadeScreen fadeScreen;
    [SerializeField] private GameObject endText;
    [SerializeField] private GameObject restartButton;
    [Space]

    [SerializeField] private GameObject characterUI;
    [SerializeField] private GameObject weaponPoolUI;
    [SerializeField] private GameObject stashUI;
    [SerializeField] private GameObject optionUI;
    [SerializeField] private GameObject inGameUI;

    private bool isEndScreenActive;

    public UI_WeaponTip weaponTip;
    public UI_ItemTip itemTip;
    [SerializeField] private UI_VolumSlider[] volumeSettings;

    private void Awake()
    {
        fadeScreen.gameObject.SetActive(true);
    }
    void Start()
    {
        SwitchTo(inGameUI);
        LockCursor();
    }

    // Update is called once per frame
    void Update()
    {

        if (isEndScreenActive)
            return;

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SwitchWithKeyTo(weaponPoolUI);
            UnlockCursor();

        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SwitchWithKeyTo(optionUI);
            UnlockCursor();
        }

        if(Input.GetKeyDown(KeyCode.B))
        {
            SwitchWithKeyTo(stashUI);
            UnlockCursor();
        }

        if(Input.GetKeyDown(KeyCode.C))
        {
            SwitchWithKeyTo(characterUI);
            UnlockCursor();
        }
        if (DialogueManager.instance != null && DialogueManager.instance.IsDialogueActive())
            return;
        if(!weaponPoolUI.activeSelf && !optionUI.activeSelf && !stashUI.activeSelf && !characterUI.activeSelf)
            LockCursor();
    }

    public void UnlockCursor()
    {
        Cursor.visible = true; // 显示鼠标箭头
        Cursor.lockState = CursorLockMode.None; // 解锁鼠标，允许其移动到屏幕外
    }

    public void LockCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked; // 锁定在屏幕中心      

    }
    public void ExitToMainMenu()
    {
        StartCoroutine(LoadMainMenuWithFade());
    }

    IEnumerator LoadMainMenuWithFade()
    {
        // 播放点击音效
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(7);

        // 确保游戏恢复运行
        Time.timeScale = 1f;

        // 关键：先存档！
        SaveManager.instance?.SaveGame();
        // 淡出
        fadeScreen.FadeOut();

        // 等待淡出完成
        yield return new WaitForSeconds(1.5f);

        // 切换到主界面
        SceneManager.LoadScene("MainMenu");
    }

    public void SwitchTo(GameObject _menu)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            bool fadeScreen = transform.GetChild(i).GetComponent<UI_FadeScreen>() != null;
            if(!fadeScreen)
                transform.GetChild(i).gameObject.SetActive(false);
        }

        if (_menu != null)
        {
            AudioManager.instance.PlaySFX(13);
            _menu.SetActive(true);
        }

        if(GameManager.instance != null)
        {
            if(_menu == inGameUI)
                GameManager.instance.PauseGame(false);
            else
                GameManager.instance.PauseGame(true);
        }
    }

    public void SwitchWithKeyTo(GameObject _menu)
    {
        if (_menu != null && _menu.activeSelf)
        {
            _menu.SetActive(false);
            CheckForInGameUI();
            return;
        }

        SwitchTo(_menu);
    }

    public void CheckForInGameUI()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if(transform.GetChild(i).gameObject.activeSelf && transform.GetChild(i).GetComponent<UI_FadeScreen>() == null)
                return;
        }
        LockCursor();
        SwitchTo(inGameUI);
    }

    //通过鼠标位置返回提示词位置
    public Vector2 GetTipPositionByMouse()
    {
        // 获取窗口大小
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        // 获取鼠标位置
        Vector2 mousePosition = Input.mousePosition;
        Vector2 tipPosition = Vector2.zero;

        // 计算新的位置，确保工具提示不会碰到鼠标位置
        if (mousePosition.x  > screenWidth / 2)
            tipPosition.x = mousePosition.x - screenWidth / 7;
        else
            tipPosition.x = mousePosition.x + screenWidth / 7;

        if (mousePosition.y > screenHeight / 2)
            tipPosition.y = mousePosition.y - screenHeight / 7;
        else 
            tipPosition.y = mousePosition.y + screenHeight / 7;

        return tipPosition;
    }

    public void SwitchOnEndScreen()
    {
        isEndScreenActive = true;
        UnlockCursor();
        fadeScreen.FadeOut();
        StartCoroutine(EndScreenCorutine());
    }

    IEnumerator EndScreenCorutine()
    {
        yield return new WaitForSeconds(1);
        endText.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        restartButton.SetActive(true);
    }

    public void RestartGameButton()
    {
        isEndScreenActive = false;
        GameManager.instance.RestartScene();
    }

    public void LoadData(GameData _data)
    {
        foreach(KeyValuePair<string,float> pair in _data.volumeSettings)
        {
            foreach(UI_VolumSlider item in volumeSettings)
            {
                if (item.parametr == pair.Key)
                    item.LoadSlider(pair.Value);
            }
        }
    }

    public void SaveData(GameData _data)
    {
        _data.volumeSettings.Clear();
        foreach (UI_VolumSlider item in volumeSettings)
        {
            _data.volumeSettings.Add(item.parametr,item.slider.value);
        }
    }
}
