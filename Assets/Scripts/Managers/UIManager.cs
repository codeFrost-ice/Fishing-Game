using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;

    [Header("Panel")]
    public Transform PanelPrepare;
    public Transform PanelOnGame;
    public Transform PanelOnGameOver;
    public Transform PanelOnPause;

    [Header("PanelPause")]
    public Image showSprite;
    public Sprite pauseSprite;
    public Sprite continueSprite;

    [Header("PanelGameOver")]
    public Transform content;
    public GameObject showFishPrefab;
    private ObjectPool<DeelwithFishPrefab> deelWithFishPrefabPool;
    public TextMeshProUGUI scoreText;

    [Header("Text")]
    public TextMeshProUGUI depthText;
    public TextMeshProUGUI LifeText;
    public TextMeshProUGUI caughtText;
    private float maxLife;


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
        PanelOnGame.gameObject.SetActive(false);
        PanelOnGameOver.gameObject.SetActive(false);
        PanelOnPause.gameObject.SetActive(false);
        PanelPrepare.gameObject.SetActive(true);

        maxLife = GameManager.Instance.Player.maxLife;

        deelWithFishPrefabPool = new ObjectPool<DeelwithFishPrefab>
        (
            createFunc: () =>
            {
                var fishPanelobj = Instantiate(showFishPrefab, content);
                var s = fishPanelobj.GetComponent<DeelwithFishPrefab>();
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
    }

    private void Update()
    {
        float life = GameManager.Instance.Player.Life;
        float depth = GameManager.Instance.curDepth;

        if (depth > 0)
        {
            depthText.text = depth.ToString("0") + "/" + GameManager.Instance.maxDepth.ToString("0");
        }
        else
        {
            depthText.text = "0/" + GameManager.Instance.maxDepth.ToString("0");
        }

        if (life >= 0)
        {
            LifeText.text = life.ToString() + "/" + maxLife.ToString();
        }
        else
        {
            LifeText.text = "0/" + maxLife.ToString();
        }

        caughtText.text = GameManager.Instance.Player.maxFishAmount.ToString() + "/" + GameManager.Instance.Player.caughtFish.Count.ToString();
        
    }

    public void StartGame()
    {
        //开携程
        Debug.Log("开始游戏或重新开始游戏");
        GameManager.Instance.isPlay = true;
        GameManager.Instance.Player.animator.enabled = true;
        GameManager.Instance.Player.animator.SetTrigger("isStartFishing");

        PanelPrepare.gameObject.SetActive(false);
        PanelOnGame.gameObject.SetActive(true);
    }

    public void PauseGame()
    {
        if (Time.timeScale == 0)
        {
            showSprite.sprite = pauseSprite;
            PanelOnPause.gameObject.SetActive(false);
            Time.timeScale = 1;
        }
        else
        {
            showSprite.sprite = continueSprite; 
            PanelOnPause.gameObject.SetActive(true);
            Time.timeScale = 0;
        }
    }

    public void EndGame()
    {
        GameManager.Instance.isPlay = false;
        PanelOnGame.gameObject.SetActive(false);
        PanelOnGameOver.gameObject.SetActive(true);
        float score = 0;
        foreach(var fish in GameManager.Instance.Player.caughtFish)
        {
            score += fish.Score;
            //fish.InitFish();
        }
        //结算分数
        scoreText.text = GameManager.Instance.canToMaxDepth.ToString("0") + " + " + score.ToString("0.00");
    }

    //没时间写了，事太多了，还是想写列表展示的
    public void ActiveFish(Fish fish)
    {
        deelWithFishPrefabPool.Get().InitData(fish);
    }


}
