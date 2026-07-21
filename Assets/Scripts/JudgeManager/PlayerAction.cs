using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerAction
{
    None,

    Observe,

    Interact,

    UseItem,

    MoveForward,

    OpenRedDoor,
    OpenWhiteDoor,
    OpenGreenDoor,

    // 실제 삐 소리에서 발생할 수 있는 행동
    StoppedDuringRealBeep,
    MovedDuringRealBeep,
    IgnoredRealBeep,

    // 가짜 삐 소리
    StoppedDuringFakeBeep,
    IgnoredFakeBeep,

    // 괴생명체 이상현상
    StoppedDuringMonsterAnomaly,
    EscapedDuringMonsterAnomaly,

    StopOnRealBeep,
    MoveDuringRealBeep,
    IgnoreFakeBeep,
    StopOnFakeBeep,

    MoveBack,

    Run,

    Anomaly,

    Escape
}