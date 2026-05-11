using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_SkillTreeSlot : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISaveManager
{
    private UI ui;
    private Image skillImage;

    [SerializeField] private int skillPrice;
    [SerializeField] private string skillName;
    [TextArea]
    [SerializeField] private string skillDescription;
    [SerializeField] private Color lockedSkillColor;
    
    public bool unlocked;

    [SerializeField] private UI_SkillTreeSlot[] shouldBeUnlocked;
    [SerializeField] private UI_SkillTreeSlot[] shouldBeLocked;


    private void OnValidate()
    {
        gameObject.name = "SkillTreeSlot_UI - " + skillName;
    }
    private void Awake()
    {
        skillImage = GetComponent<Image>();
        ui = GetComponentInParent<UI>();

        GetComponent<Button>().onClick.AddListener(UnlockSkillSlot);
    }
    private void Start()
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (unlocked)
            skillImage.color = Color.white;
        else
            skillImage.color = lockedSkillColor;
    }

    public void UnlockSkillSlot()
    {
        if (unlocked == true)
            return;
        //这里的错误是：不管下面成不成立，钱够了就扣除
        if (PlayerManager.instance.HaveEnoughMoney(skillPrice) == false)
            return;

        for (int i = 0; i < shouldBeUnlocked.Length; i++)
        {
            if(shouldBeUnlocked[i].unlocked == false)
            {
                Debug.Log("不能解锁技能");
                return;
            }
        }

        for(int i = 0;i < shouldBeLocked.Length;i++)
        {
            if(shouldBeLocked[i].unlocked == true)
            {
                Debug.Log("不能解锁技能");
                return;
            }
        }

        unlocked = true;
        skillImage.color = Color.white;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(skillDescription,skillName);

        Vector2 tipPosition = ui.GetTipPositionByMouse();
        ui.skillToolTip.transform.position = tipPosition;

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.HideToolTip();
    }

    public void LoadData(GameData _data)
    {
        if (_data.skillTree.TryGetValue(skillName, out bool value))
        {
            unlocked = value;
            UpdateVisual();
        }
    }

    public void SaveData(ref GameData _data)
    {
        _data.skillTree[skillName] = unlocked;
    }
}
