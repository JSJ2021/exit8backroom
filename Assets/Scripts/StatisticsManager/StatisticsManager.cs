using System.Collections.Generic;
using UnityEngine;

public class StatisticsManager : MonoBehaviour
{
    private Dictionary<string, CommandStat>
        commandStats = new();

    private Dictionary<string, AnomalyStat>
        anomalyStats = new();
    public void RecordCommand(
    CommandData command,
    bool success)
    {
        if (!commandStats.TryGetValue(
                command.Id,
                out CommandStat stat))
        {
            stat = new CommandStat
            {
                CommandId = command.Id
            };

            commandStats.Add(
                command.Id,
                stat);
        }

        stat.AppearCount++;

        if (success)
            stat.SuccessCount++;
        else
            stat.FailCount++;
    }

    public void RecordAnomaly(
    AnomalyData anomaly,
    bool success)
    {
        if (anomaly == null)
            return;

        if (!anomalyStats.TryGetValue(
                anomaly.Id,
                out AnomalyStat stat))
        {
            stat = new AnomalyStat
            {
                AnomalyId = anomaly.Id
            };

            anomalyStats.Add(
                anomaly.Id,
                stat);
        }

        stat.AppearCount++;

        if (success)
            stat.SuccessCount++;
        else
            stat.FailCount++;
    }

    public void PrintStatistics()
    {
        Debug.Log(
            "========== COMMAND STATS ==========");

        foreach (var stat
                 in commandStats.Values)
        {
            Debug.Log(
                $"{stat.CommandId} " +
                $"Appear:{stat.AppearCount} " +
                $"Success:{stat.SuccessCount} " +
                $"Fail:{stat.FailCount} " +
                $"Rate:{stat.SuccessRate:P}");
        }

        Debug.Log(
            "========== ANOMALY STATS ==========");

        foreach (var stat
                 in anomalyStats.Values)
        {
            Debug.Log(
                $"{stat.AnomalyId} " +
                $"Appear:{stat.AppearCount} " +
                $"Success:{stat.SuccessCount} " +
                $"Fail:{stat.FailCount} " +
                $"Rate:{stat.SuccessRate:P}");
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9))
        {
            PrintStatistics();
        }
    }
}