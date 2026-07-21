using System;
using UnityEngine;

[Serializable]
public class ZoneRoundBinding
{
    [SerializeField]
    private ZoneData zone;

    [SerializeField]
    private NoteSpawner noteSpawner;

    public ZoneData Zone => zone;

    public NoteSpawner NoteSpawner => noteSpawner;
}