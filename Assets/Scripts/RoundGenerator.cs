using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoundGenerator
{
    public RoundData Generate(ZoneData zone)
    {
        EnvironmentData environment =
            zone.Environments[
                Random.Range(
                    0,
                    zone.Environments.Count)];

        CommandData command =
            environment.AvailableCommands[
                Random.Range(
                    0,
                    environment.AvailableCommands.Count)];

        AnomalyData anomaly = null;

        if (Random.value < zone.AnomalyChance)
        {
            anomaly =
                environment.AvailableAnomalies[
                    Random.Range(
                        0,
                        environment.AvailableAnomalies.Count)];
        }

        return new RoundData
        {
            Environment = environment,
            Command = command,
            Anomaly = anomaly
        };
    }
}
