using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public DungeonGenerator Generator;
    public PlayerHealth PlayerHp;
    public RunLogger Logger;
    public RunSummaryUI SummaryUI;
    public int RunSeed = 4471;
    public int RunCoins = 0;
    public int MetaCrystals = 0;
    public int KillsCount = 0;
    public string LastDeathReason = "Unknown";
    private float _runStartTime;
    private bool _runFinished = false;
    private const string MetaKey = "MetaCrystals";
    private const string NextSeedKey = "NextRunSeed";
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        MetaCrystals = PlayerPrefs.GetInt(MetaKey, 0);
        RunSeed = PlayerPrefs.GetInt(NextSeedKey, RunSeed);
    }
    private void Start()
    {
        StartNewRun(RunSeed);
    }
    public void StartNewRun(int seed)
    {
        RunSeed = seed;
        RunCoins = 0;
        KillsCount = 0;
        LastDeathReason = "None";
        _runStartTime = Time.time;
        _runFinished = false;
        if (PlayerHp != null)
        {
            PlayerHp.OnPlayerDied -= HandlePlayerDied;
            PlayerHp.OnPlayerDied += HandlePlayerDied;
        }
        if (Generator != null)
        {
            Generator.GenerateFloor(1, RunSeed);
        }
    }
    public void RegisterEnemyKill(int coins)
    {
        KillsCount++;
        RunCoins += coins;
    }
    public void AdvanceFloorOrWin()
    {
        if (_runFinished)
        {
            return;
        }
        if (Generator != null && Generator.CurrentFloor < 3)
        {
            Generator.GenerateNextFloor();
        }
        else
        {
            FinishRun("Victory");
        }
    }
    private void HandlePlayerDied()
    {
        if (_runFinished)
        {
            return;
        }
        FinishRun(LastDeathReason);
    }
    private void FinishRun(string outcome)
    {
        _runFinished = true;
        int currentFloor = Generator != null ? Generator.CurrentFloor : 1;
        float duration = Time.time - _runStartTime;
        int earnedCrystals = Mathf.Max(5, KillsCount * 2 + currentFloor * 10);
        MetaCrystals += earnedCrystals;
        PlayerPrefs.SetInt(MetaKey, MetaCrystals);
        PlayerPrefs.Save();
        if (Logger != null)
        {
            Logger.LogRun(RunSeed, duration, currentFloor, outcome);
        }
        if (SummaryUI != null)
        {
            SummaryUI.ShowSummary(
                currentFloor,
                duration,
                KillsCount,
                earnedCrystals,
                MetaCrystals,
                outcome
            );
        }
    }
    public void InstantRestart()
    {
        int nextSeed = RunSeed + 1;
        PlayerPrefs.SetInt(NextSeedKey, nextSeed);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}