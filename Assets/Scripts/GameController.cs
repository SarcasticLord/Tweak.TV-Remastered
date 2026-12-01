using System;
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.IO;
using Unity.VisualScripting;
public class GameController : MonoBehaviour
{
    //GameController Script by Christian Andrion

    public static GameController instance { get; private set; }
    public static event Action<int> OnViewCountChanged;
    public static event Action<float> OnViewerRetentionChanged;
    public static event Action<BaseEnemy.EnemyType> OnEnemyKilled;

    SubwayLights[] subwayLight;

    //Enemy related stuff
    [Header("Enemy Count")] 
    #region 
    public int currEnemyCount = 0;
    public int maxEnemyCount = 20;
    public BaseEnemy.EnemyType lastEnemyKilled;
    #endregion

    [Header("Viewer Count")]
    #region 
    [SerializeField] private int _viewCount;
    public int viewCount
    {
        get { return _viewCount; }
        set 
        {
            _viewCount = Mathf.Clamp(value,0,999999);

            if(_viewCount > maxViewership)
                maxViewership = _viewCount;

            OnViewCountChanged?.Invoke(_viewCount); //Update views on the GUI
        }
    }
    [SerializeField] private float _maxViewerRetention = 5f;
    [SerializeField] private float _minViewerRetention = -3f; 
    [SerializeField] private float _viewerRetention = 1f; //Weighted value that adds or decreases viewers over time
    public float viewerRetention
    {
        get {return _viewerRetention;}
        set
        {
            _viewerRetention = Mathf.Clamp(value, _minViewerRetention, _maxViewerRetention);
            OnViewerRetentionChanged?.Invoke(_viewerRetention);
        }
    }

    public enum ViewerRetentionCategories {TASK, SHMOVEMENT, VIOLENCE, RISKY, VANDALISM}

    private float baseShmovementMult = 2f;
    [SerializeField]private float shmovementMult;
    private float baseViolenceMult = 2f;
    [SerializeField] private float violenceMult;
    private float baseRiskyMult = 2f;
    [SerializeField] private float riskyMult;
    private float baseVandalismMult = 2f;
    [SerializeField] private float vandalismMult;

    private float baseEasyEnemyMult = 2f;
    [SerializeField] private float easyEnemyMult;
    private float baseMidEnemyMult = 2f;
    [SerializeField] private float midEnemyMult;
    private float viewChangeTime;
    #endregion

    [Header("Stream Sniper")]
    #region 
    [SerializeField] private GameObject streamSniper;
    private Transform streamSniperSpawnpoint;
    [SerializeField] private float streamSniperCooldown = 120f;
    [SerializeField] private static float streamSniperSpawnTimer = 0f;
    [SerializeField] private float streamSniperSpawnChance = 0f;
    [SerializeField] private float currentStreamSniperSpawnChance;
    private Coroutine _activeWeightedChanceToSpawnSniper;
    #endregion

    [Header("Statistics")]
    #region 
    public static int enemiesKilled;
    public static float streamLength;
    public static int maxViewership;
    public static int subscriberCount;
    public int subscribersGained; 
    #endregion

    [Header("Click audio")]
    [SerializeField] private AudioSource audio;

    public static bool gameStarted = false;

    public void Awake()
    {
        //Singleton design patttern
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        Debug.Log("Game Started"); //Why just addressed?????
        streamLength = 0;
        viewCount = 0;
        maxViewership = viewCount;


        StopAllCoroutines(); //For safety
        streamSniperSpawnpoint = GameObject.Find("StreamSniperSpawn").transform;
        gameStarted = true;
        if(audio!=null){audio.volume = 0.0f;}
        
        subwayLight = FindObjectsOfType<SubwayLights>();

        //Viewer Retention Base stats
        viewerRetention = 1f;
        shmovementMult = baseShmovementMult;
        violenceMult = baseViolenceMult;
        riskyMult = baseRiskyMult;
        vandalismMult = baseVandalismMult;
        easyEnemyMult = baseEasyEnemyMult;
        midEnemyMult = baseMidEnemyMult;
        
        //Reset Viewership stats
        enemiesKilled = 0;
        streamLength = 0;
        maxViewership = 0;
        
        //Reset enemy count
        currEnemyCount = 0;
        StartCoroutine(nameof(ChangeViewesOverTime));
        StartCoroutine(nameof(ChangeViewerRetention));
        currentStreamSniperSpawnChance = UnityEngine.Random.Range(0f, 1.0f);
        _activeWeightedChanceToSpawnSniper = StartCoroutine(nameof(WeightedChanceToSpawnSniper));
        
        TaskMasterScript.instance.StartTaskMasterScript();
        GrafittiChallenge.instance.StartGrafittiChallenge();
        TweakManager.instance.StartTweakManager();
        checkForImmediateStreamSniperSpawn();
        
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && audio != null)
        {
            audio.Play();
        }
    }

    

    public void StopGame()
    {
        streamLength = InGameUIController.gameTime;
        Debug.Log("Stream Length: " + streamLength);
        gameStarted = false;
        StopAllCoroutines();

        audio.volume = 1.0f;

    }

    //Called in EnemySpawner.cs script 
    public bool increaseCurrEnemyCount()
    {
        if (currEnemyCount < maxEnemyCount)
        {
            currEnemyCount++;
            return true;
        }
        return false;
    }

    void checkForImmediateStreamSniperSpawn()
    {
        if(TweakManager.instance.streamSniperImmediately){SpawnStreamSniper();}
    }

    //Called in BaseEnemy.cs
    public void decreaseCurrEnemyCount(BaseEnemy.EnemyType killedEnemyType) 
    {
        lastEnemyKilled = killedEnemyType;
        //Handle viewer retention increases depending on enemy
        switch(killedEnemyType)
        {
            case BaseEnemy.EnemyType.RAT:
                IncreaseViewerRetention(ViewerRetentionCategories.VIOLENCE,0.2f * easyEnemyMult);
                easyEnemyMult = Mathf.Clamp(easyEnemyMult - 0.10f, 0, baseEasyEnemyMult);
                break;
            case BaseEnemy.EnemyType.BEE:
                IncreaseViewerRetention(ViewerRetentionCategories.VIOLENCE,0.3f * midEnemyMult);
                midEnemyMult = Mathf.Clamp(midEnemyMult - 0.10f, 0, baseMidEnemyMult);
                break;
            case BaseEnemy.EnemyType.SPIDER:
                IncreaseViewerRetention(ViewerRetentionCategories.VIOLENCE, 0.4f * midEnemyMult);
                midEnemyMult = Mathf.Clamp(midEnemyMult - 0.10f, 0, baseMidEnemyMult);
                break;
            default:
                Debug.LogError("Invalid enemy type" + killedEnemyType);
                break;
        }
        if(currEnemyCount > 0)
        {
            currEnemyCount--;
        }
        enemiesKilled++;
        OnEnemyKilled?.Invoke(lastEnemyKilled);
    }

    public void ChangeViews()
    {
        float newRetention = UnityEngine.Random.Range(0,1f); //Random roll if your gonna lose or gain a viewer
        if(newRetention < viewerRetention)
        {
            viewCount += (int)MathF.Ceiling(viewerRetention);    
        }
        else
        {
            float viewDelta = viewerRetention > 0 ? -MathF.Ceiling(viewerRetention) : MathF.Floor(viewerRetention);
            //If viewer retention is between 0 and 1 decrease by 1
            //Else if viewer retention is in the negatives decreases by that negative value
            Debug.Log("ViewRetention: " + viewDelta);
            viewCount += (int)viewDelta;
            if (TweakManager.instance.doubleViewSpeed)
            {
                viewCount += (int)viewDelta; //If the tweak is on, reduce it quicker
            }
        }

        if(viewCount > maxViewership)
        {
            maxViewership = viewCount;
        }
        
        
        // if (InGameUIController.gameTime <= 60) return; //Prevent streamsniper from spawning before a minute passes

        // if (viewCount <= 0)
        // {
        //     streamSniperSpawnTimer = 999f; //Im tired, I think this is what was breaking it before, so instead of directly calling the function lets just overcap the time
        // }
    }

    //Called in other scripts to increase viewer retention
    public void IncreaseViewerRetention(ViewerRetentionCategories category, float increaseViewerRetention)
    {
        switch(category)
        {
            case ViewerRetentionCategories.TASK:
                viewerRetention += increaseViewerRetention; 
                break;
            case ViewerRetentionCategories.SHMOVEMENT:
                viewerRetention += increaseViewerRetention * shmovementMult;
                shmovementMult = Mathf.Clamp(shmovementMult - 0.05f, 0, baseShmovementMult); //Lower multiplier every time we increase retention
                break;
            case ViewerRetentionCategories.VIOLENCE:
                viewerRetention += increaseViewerRetention; //Calculation done in decreaseCurrEnemyCount 
                break;
            case ViewerRetentionCategories.RISKY:
                viewerRetention += increaseViewerRetention * riskyMult;
                riskyMult = Mathf.Clamp(riskyMult - 0.05f, 0, baseRiskyMult);
                break;
            case ViewerRetentionCategories.VANDALISM:
                viewerRetention += increaseViewerRetention * vandalismMult;
                vandalismMult = Mathf.Clamp(vandalismMult - 0.01f,0,baseVandalismMult);
                break;
            default:
                Debug.LogError("Invalid viewer retention category: " + category);
                break;
        }

    }

    public void DecreaseViewerRetention(float decreaseViewerRetention = 0)
    {
        if (InGameUIController.gameTime <= 15) return;// 15 second grace period

        if (decreaseViewerRetention == 0)//Natural Viewer retention decrease rate
        {
            float viewRetMult = viewerRetention > 0 ? Mathf.CeilToInt(viewerRetention) : 1;
            viewerRetention -= 0.02f * viewRetMult;
        }
        else
        {
            //Allow other scripts to choose a value to decrease view count by
            viewerRetention -= decreaseViewerRetention; 
        }
    }

    //Looping coroutine that has the view increase and view decrease rates fight
    IEnumerator ChangeViewesOverTime()
    {
        while (gameStarted)
        {
            viewChangeTime = UnityEngine.Random.Range(1f, 3f);
            ChangeViews();
            yield return new WaitForSeconds(viewChangeTime);
        }
    }

    IEnumerator ChangeViewerRetention()
    {
        while(gameStarted)
        {
            DecreaseViewerRetention();
            yield return new WaitForSeconds(1f);
        }
    }

    private IEnumerator WeightedChanceToSpawnSniper()
    {
        WaitForSeconds waitTime = new WaitForSeconds(1f);
        yield return waitTime;

        while(streamSniperSpawnChance <= currentStreamSniperSpawnChance)
        {
            if(streamSniperSpawnTimer < streamSniperCooldown)
            {
                streamSniperSpawnTimer += 1f;
            }

            else //if streamSniperSpawnChance = 1, 100% chance to spawn StreamSniper
            {
                yield return new WaitForSecondsRealtime(5f); 
                streamSniperSpawnChance = UnityEngine.Random.Range(0f,1f);
                currentStreamSniperSpawnChance -= 0.1f;
                //If spawn chance fails, wait 5 seconds before trying again
            }
            yield return waitTime;
        }
        SpawnStreamSniper();
    }

    public void SpawnStreamSniper()
    {
        foreach(SubwayLights light in subwayLight)
        {
            light.StartFlickering();
        }

        Debug.Log("Spawning New Stream Sniper");
        Instantiate(streamSniper, streamSniperSpawnpoint.position, streamSniper.transform.rotation);
        streamSniperSpawnTimer = 0f;//Reset stream sniper spawn timer
        streamSniperSpawnChance = 0f;//Reset stream sniper spawn chance
        currentStreamSniperSpawnChance = UnityEngine.Random.Range(0f, 1f);
        if(_activeWeightedChanceToSpawnSniper != null)
        {
            StopCoroutine(_activeWeightedChanceToSpawnSniper);
        }
        _activeWeightedChanceToSpawnSniper = StartCoroutine(nameof(WeightedChanceToSpawnSniper));
    }

    public void ConvertViewsToSubscribers()
    {
        subscribersGained = Mathf.FloorToInt(viewCount * 0.1f); //10% of final view count become subscribers
        subscriberCount += subscribersGained;
    }
}
