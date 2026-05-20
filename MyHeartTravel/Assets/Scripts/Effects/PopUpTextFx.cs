using TMPro;
using UnityEngine;

public class PopupTextFx : MonoBehaviour
{
    [Header("移动")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float randomSpread = 0.5f;

    [Header("消失")]
    [SerializeField] private float lifeTime = 1f;
    [SerializeField] private float fadeSpeed = 2f;

    private TextMeshPro tmp;
    private Vector3 moveDirection;
    private float timer;

    void Awake()
    {
        tmp = GetComponent<TextMeshPro>();
    }

    void Start()
    {
        // 随机方向
        float x = Random.Range(-randomSpread, randomSpread);
        float y = Random.Range(0.5f, 1.5f);
        moveDirection = new Vector3(x, y, 0).normalized;

        timer = lifeTime;
    }

    void Update()
    {
        // 移动
        transform.position += moveDirection * moveSpeed * Time.deltaTime;

        // 生命周期
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Color c = tmp.color;
            c.a -= fadeSpeed * Time.deltaTime;
            tmp.color = c;

            if (c.a <= 0)
                Destroy(gameObject);
        }
    }

    public void SetText(string text)
    {
        if (tmp != null)
            tmp.text = text;
    }

    public void SetColor(Color color)
    {
        if (tmp != null)
            tmp.color = color;
    }
}