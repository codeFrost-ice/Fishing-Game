using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;

    public TweenUtils tweenUI;

    [Header("Panel")]
    public Transform PanelPrepare;
    public Transform PanelOnGame;
    public Transform PanelOnGameOver;
    public Transform PanelOnPause;
    public Transform Title;

    [Header("PanelPause")]
    public Image showSprite;
    public Sprite pauseSprite;
    public Sprite continueSprite;

    [Header("PanelGameOver")]
    public Transform content;
    public GameObject showFishPrefab;
    private ObjectPool<DealWithFishPrefab> deelWithFishPrefabPool;
    public TextMeshProUGUI scoreText;

    [Header("Text")]
    public TextMeshProUGUI depthText;
    public TextMeshProUGUI LifeText;
    public TextMeshProUGUI caughtText;
    private float maxLife;

    private Dictionary<FishType, DealWithFishPrefab> dealwithFishDict = new Dictionary<FishType, DealWithFishPrefab>();
    private GameManager gameManager;
    private bool isGameOver;

    [Header("UI动效")]
    // 540 参考宽度，620 足够把 300 宽的面板移出屏幕
    private const float SlideOffset = 620f;
    private Vector2 titleHomePos;
    private Vector2 prepareGameHomePos;
    private Vector2 onGameHomePos;
    private Vector2 pauseHomePos;
    private Vector2 gameOverHomePos;
    private Coroutine pauseRoutine;


    public static UIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<UIManager>();

                if (_instance == null)
                {
                    GameObject obj = new GameObject("UIManager");
                    _instance = obj.AddComponent<UIManager>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void Start()
    {
        Title.gameObject.SetActive(true);
        PanelOnGame.gameObject.SetActive(false);
        PanelOnGameOver.gameObject.SetActive(false);
        PanelOnPause.gameObject.SetActive(false);
        PanelPrepare.gameObject.SetActive(true);

        gameManager = GameManager.Instance;
        maxLife = gameManager.Player.maxLife;

        // 记录面板的“原位”，补间被打断后也能回到正确位置
        titleHomePos = ((RectTransform)Title).anchoredPosition;
        prepareGameHomePos = ((RectTransform)PanelPrepare).anchoredPosition;
        onGameHomePos = ((RectTransform)PanelOnGame).anchoredPosition;
        pauseHomePos = ((RectTransform)PanelOnPause).anchoredPosition;
        gameOverHomePos = ((RectTransform)PanelOnGameOver).anchoredPosition;

        deelWithFishPrefabPool = new ObjectPool<DealWithFishPrefab>
        (
            createFunc: () =>
            {
                var fishPanelobj = Instantiate(showFishPrefab, content);
                var s = fishPanelobj.GetComponent<DealWithFishPrefab>();
                return s;
            },
            actionOnGet: (s) =>
            {
                s.gameObject.SetActive(true);
            },
            actionOnRelease: (s) =>
            {
                s.gameObject.SetActive(false);
            },
            actionOnDestroy: (source) =>
            {
                Destroy(source.gameObject);
            },
            collectionCheck: true,
            defaultCapacity: 5,
            maxSize: 10
        );

        // tweenUI.Slide((RectTransform)Title, new Vector2(0f, SlideOffset), titleHomePos, 0.3f, null);
        // tweenUI.Slide((RectTransform)PanelPrepare, new Vector2(0f, -SlideOffset), prepareGameHomePos, 0.3f, null);

    }

    private void Update()
    {
        Fishhook player = gameManager.Player;
        float life = player.Life;
        float depth = gameManager.curDepth;
        float maxDepth = gameManager.maxDepth;

        depthText.text = (depth > 0 ? depth.ToString("0") : "0") + "/" + maxDepth.ToString("0");
        LifeText.text = (life > 0 ? life.ToString("0") : "0") + "/" + maxLife.ToString("0");
        caughtText.text = player.caughtFish.Count + "/" + player.maxFishAmount;
    }

    public void StartGame()
    {
        isGameOver = false;
        ReleaseAllFishPanels();

        GameManager.Instance.isPlay = true;
        GameManager.Instance.Player.animator.enabled = true;
        GameManager.Instance.Player.animator.SetTrigger("isStartFishing");

        PanelOnGame.gameObject.SetActive(true);
        tweenUI.Slide((RectTransform)PanelOnGame, new Vector2(0f, SlideOffset), onGameHomePos, 0.3f, null);
        tweenUI.Slide((RectTransform)PanelPrepare, prepareGameHomePos, new Vector2(0f, -SlideOffset), 0.3f, () => { PanelPrepare.gameObject.SetActive(false); });
        tweenUI.Slide((RectTransform)Title, titleHomePos, new Vector2(0f, SlideOffset), 0.3f, () => { Title.gameObject.SetActive(false); });
        if (PanelOnGameOver.gameObject.activeSelf)
        {
            tweenUI.Slide((RectTransform)PanelOnGameOver, gameOverHomePos, new Vector2(SlideOffset, 0f), 0.3f, () => { PanelOnGameOver.gameObject.SetActive(false); });
        }
    }

    public void ExitGame()
    {
        RectTransform onGme = (RectTransform)PanelOnGame;
        onGme.anchoredPosition = onGameHomePos;
        PanelOnGame.gameObject.SetActive(false);
        PanelPrepare.gameObject.SetActive(true);
        Title.gameObject.SetActive(true);
        tweenUI.Slide((RectTransform)PanelPrepare, new Vector2(0f, -SlideOffset), prepareGameHomePos, 0.3f, null);
        tweenUI.Slide((RectTransform)Title, new Vector2(0f, SlideOffset), titleHomePos, 0.3f, null);
        if (PanelOnGameOver.gameObject.activeSelf)
        {
            tweenUI.Slide((RectTransform)PanelOnGameOver, gameOverHomePos, new Vector2(SlideOffset, 0f), 0.3f, () => { PanelOnGameOver.gameObject.SetActive(false); });
        }
    }

    public void PauseGame()
    {
        // 滑入/滑出动画进行中忽略重复点击，避免位置错乱
        if (pauseRoutine != null) return;

        RectTransform pausePanel = (RectTransform)PanelOnPause;
        if (Time.timeScale == 0)
        {
            // 继续游戏：面板向右滑出，结束后隐藏
            showSprite.sprite = pauseSprite;
            Time.timeScale = 1;
            pauseRoutine = tweenUI.SlideOut(pausePanel, new Vector2(SlideOffset, 0f), 0.2f, () =>
            {
                PanelOnPause.gameObject.SetActive(false);
                pauseRoutine = null;
            });
        }
        else
        {
            // 暂停：面板从屏幕右侧滑入
            showSprite.sprite = continueSprite;
            pausePanel.anchoredPosition = pauseHomePos;
            PanelOnPause.gameObject.SetActive(true);
            Time.timeScale = 0;
            pauseRoutine = tweenUI.SlideIn(pausePanel, new Vector2(SlideOffset, 0f), 0.2f, () =>
            {
                pauseRoutine = null;
            });
        }
    }

    public void EndGame()
    {
        //每条鱼结算完都会调用一次 EndGame，这里只允许执行一次
        if (isGameOver) return;
        isGameOver = true;

        gameManager.isPlay = false;
        PanelOnGame.gameObject.SetActive(false);
        PanelOnGameOver.gameObject.SetActive(true);

        // 结算面板从屏幕右侧滑入
        RectTransform gameOverPanel = (RectTransform)PanelOnGameOver;
        gameOverPanel.anchoredPosition = gameOverHomePos;
        tweenUI.SlideIn(gameOverPanel, new Vector2(SlideOffset, 0f), 0.3f);

        float score = 0;
        foreach (var fish in gameManager.Player.caughtFish)
        {
            score += fish.Score;
        }
        //结算分数
        scoreText.text = score.ToString("0");
        ReleaseAllFishPanels();
        ShowFish();
    }

    public void ShowFish()
    {
        foreach (var fish in gameManager.Player.caughtFish)
        {
            // 用 TryGetValue 判断键是否存在，直接用索引器对不存在的类型会抛 KeyNotFoundException
            if (dealwithFishDict.TryGetValue(fish.type, out DealWithFishPrefab panel) && panel != null)
            {
                panel.AddAmount();
                continue;
            }

            panel = deelWithFishPrefabPool.Get();
            panel.InitData(fish);
            panel.AddAmount();                  // 第一条鱼也要计数为 1
            dealwithFishDict[fish.type] = panel;
        }
    }

    private void ReleaseAllFishPanels()
    {
        if (dealwithFishDict.Count == 0) return;
        foreach (var kv in dealwithFishDict)
        {
            if (kv.Value != null)
            {
                deelWithFishPrefabPool.Release(kv.Value);
            }
        }
        dealwithFishDict.Clear();
    }

    public void ShowGameOverPanel()
    {
        RectTransform rt = (RectTransform)PanelOnGameOver;
        PanelOnGameOver.gameObject.SetActive(true);
        tweenUI.SlideIn(rt, new Vector2(600f, 0f), 0.3f);   // 600 ≈ 540 参考宽度，从屏幕外进
    }

}
