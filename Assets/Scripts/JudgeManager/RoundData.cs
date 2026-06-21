using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoundData
{
    public EnvironmentData Environment; //환경

    public CommandData Command; // 명령

    public AnomalyData Anomaly; // 이상현상

    public bool IsCommandRevealed;

    public bool HasNote;
    public bool HasAnomaly
    {
        get
        {
            return Anomaly != null;
        }
    }
}
