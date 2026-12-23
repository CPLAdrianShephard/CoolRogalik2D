using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public DungeonGenerator Generator;
    public PlayerHealth PlayerHp;
    public RunLogger Logger;
    public int RunSeed = 4471;
    public int RunCoins = 0;
    public int MetaCrystals = 0;
    public int KillsCount = 0;
    public string LastDeathReason = "Unknown";
    private float _runStartTime;
    private const string MetaKey = "MetaCrystals";
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        MetaCrystals = PlayerPrefs.GetInt(MetaKey, 0);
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
        if (PlayerHp != null)
        {
            PlayerHp.OnPlayerDied -= HandlePlayerDied;
            PlayerHp.OnPlayerDied += HandlePlayerDied;
        }
        Generator.GenerateFloor(1, RunSeed);
    }
    public void RegisterEnemyKill(int coins)
    {
        KillsCount++;
        RunCoins += coins;
    }
    public void AdvanceFloorOrWin()
    {
        if (Generator.CurrentFloor < 3)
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
        FinishRun(LastDeathReason);
    }
    private void FinishRun(string outcome)
    {
        float duration = Time.time - _runStartTime;
        int earnedCrystals = Mathf.Max(5, KillsCount * 2 + Generator.CurrentFloor * 10);
        MetaCrystals += earnedCrystals;
        PlayerPrefs.SetInt(MetaKey, MetaCrystals);
        PlayerPrefs.Save();
        if (Logger != null)
        {
            Logger.LogRun(RunSeed, duration, Generator.CurrentFloor, outcome);
        }
    }
    public void InstantRestart()
    {
        int nextSeed = RunSeed + 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        RunSeed = nextSeed;
    }
}