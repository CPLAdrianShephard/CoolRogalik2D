using System.IO;
using UnityEngine;

public class RunLogger : MonoBehaviour
{
    private const string FileName = "runs.csv";
    public void LogRun(int seed, float duration, int floorNumber, string deathReason)
    {
        string path = Path.Combine(Application.persistentDataPath, FileName);
        if (!File.Exists(path))
        {
            File.WriteAllText(path, "Seed;DurationSec;Floor;Outcome\n");
        }
        string line = $"{seed};{duration:F0};{floorNumber};{deathReason}\n";
        File.AppendAllText(path, line);
    }
}