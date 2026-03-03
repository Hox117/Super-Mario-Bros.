using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
    public int TotalTime;

    public ScoreEntry(string name, int score, int totalTime)
    {
        playerName = name;
        this.score = score;
        this.TotalTime = totalTime;
    }
}
