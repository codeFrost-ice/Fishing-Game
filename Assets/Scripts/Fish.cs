using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Fish : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Canvas canva;
    private HingeJoint2D caughtJoint;
    private TextMeshProUGUI numText;

    private Vector2 initPos;
    private Quaternion initRot;
    private Vector2 initScale;

    [Header("属性")]
    [SerializeField] private float speed;
    [SerializeField] private float score;
    private int direction = 1;                  //方向
    [SerializeField] private bool isCaught;     //是否被钓了
    public string fishType;

    public float Score
    {
        get => score;
        private set => score = value;
    }

    [Header("边界")]
    [SerializeField] private float headBound;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        caughtJoint = GetComponent<HingeJoint2D>();
        numText = GetComponentInChildren<TextMeshProUGUI>();
        canva = GetComponentInChildren<Canvas>();
    }

    void Start()
    {
        caughtJoint.enabled = false;
        numText.text = "+" + score.ToString();

        initPos = transform.position;
        initRot = transform.rotation;
        initScale = transform.localScale;
    }

    private void FixedUpdate()
    {
        if (!isCaught && GameManager.Instance.isPlay)
        {
            Move();
        }
    }

    void Update()
    {
        headBound = transform.localScale.y > 0 ? spriteRenderer.bounds.max.x : spriteRenderer.bounds.min.x;
    }

    private void Move()
    {
        //移动
        rb.velocity = new Vector2(speed * direction, rb.velocity.y);

        //转向
        if (direction > 0 && Mathf.Abs(headBound - GameManager.Instance.RightBound) <= 0.05f)
        {
            direction = -1;
            transform.localScale *= -1;
        }
        else if (direction < 0 && Mathf.Abs(headBound - GameManager.Instance.LeftBound) <= 0.05f)
        {
            direction = 1;
            transform.localScale *= -1;
        }
    }

    #region 外部调用

    public void InitFish()
    {
        rb.velocity = Vector3.zero;
        rb.gravityScale = 0f;
        transform.localPosition = initPos;
        transform.localRotation = initRot;
        transform.localScale = initScale;
    }

    public Fish CaughtedByFishhook(Rigidbody2D playerRb)
    {
        isCaught = true;

        //速度归0，位置变为垂直
        transform.localScale = Vector3.one;
        rb.velocity = Vector2.zero;
        rb.transform.rotation = Quaternion.identity;
        rb.gravityScale = 2f;

        transform.position = playerRb.position - caughtJoint.anchor;
        transform.parent = playerRb.gameObject.transform;

        caughtJoint.enabled = true;
        caughtJoint.connectedBody = playerRb;
        return this;
    }

    public void SettleementFish(Vector2 force)
    {
        if(caughtJoint != null)
        {
            caughtJoint.enabled = false;
            Debug.Log(force);
            rb.AddForce(force, ForceMode2D.Impulse);
            //启动协程转换为分数
            StartCoroutine(DealWithScore());
        }
    }

    public void SetPos(Vector2 pos, float duration)
    {
        transform.position = pos;
        transform.rotation = Quaternion.Euler(0, 0, -90);
        if (direction < 0)
        {
            transform.localScale = new Vector3(1f, -1f, 1f);
        }
        else
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }

    }

    #endregion

    private IEnumerator DealWithScore()
    {
        yield return new WaitForSeconds(1f);
        float elapsedTime = 0f;
        float transitionDuration = 3f;
        Color newSpriteColor = spriteRenderer.color;

        while (elapsedTime < transitionDuration)
        {
            rb.gravityScale = 0.5f;
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / transitionDuration;

            // 使用Lerp计算透明度
            float spriteAlpha = Mathf.Lerp(1f, 0f, progress); // 从1到0
            float textAlpha = Mathf.Lerp(0f, 1f, progress);   // 从0到1

            canva.transform.rotation = Quaternion.identity;
            // 更新SpriteRenderer透明度
            if (spriteRenderer != null)
            {
                newSpriteColor.a = spriteAlpha;
                spriteRenderer.color = newSpriteColor;
            }

            // 更新Text元素透明度
            if(numText != null)
            {
                numText.alpha = textAlpha;
            }
        }

        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
        UIManager.Instance.EndGame();
    }
}
