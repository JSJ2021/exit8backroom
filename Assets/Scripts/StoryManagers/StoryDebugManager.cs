using UnityEngine;

public class StoryDebugManager : MonoBehaviour
{
    [SerializeField]
    private RoundManager roundManager;

    [SerializeField]
    private StoryManager storyManager;

    private Vector2 scrollPos;

    private bool isOpen;

    private string debugFlag;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F8))
        {
            isOpen = !isOpen;
        }
    }

    private void AddStep(int amount)
    {
        roundManager.State.CurrentStep += amount;

        storyManager.CheckEvents(
            roundManager.State);

        Debug.Log(
            $"Step Added : {amount}\n" + $"CurrentStep : {roundManager.State.CurrentStep}");
    }

    private void AddFlag()
    {
        if (string.IsNullOrEmpty(
            debugFlag))
            return;

        roundManager.State.AddFlag(
            debugFlag);

        Debug.Log(
            $"Debug Flag Added : {debugFlag}");
    }

    private void DrawButtons()
    {
        if (GUILayout.Button("+1 Step"))
        {
            AddStep(1);
        }

        if (GUILayout.Button("+5 Step"))
        {
            AddStep(5);
        }

        if (GUILayout.Button("+10 Step"))
        {
            AddStep(10);
        }
    }

    private void DrawState()
    {
        GameState state =
            roundManager.State;

        GUILayout.Label(
            $"Current Step : {state.CurrentStep}");

        GUILayout.Label(
            $"Success : {state.SuccessCount}");

        GUILayout.Label(
            $"Fail : {state.FailedCount}");
    }

    private void OnGUI()
    {
        if (!isOpen)
            return;

        GUILayout.BeginArea(
            new Rect(20, 20, 400, 400),
            GUI.skin.box);

        scrollPos = GUILayout.BeginScrollView(
            scrollPos,
            GUILayout.Width(380),
            GUILayout.Height(380));

        DrawState();

        GUILayout.Space(10);

        DrawButtons();

        GUILayout.Space(20);

        GUILayout.Label("Add Flag");

        debugFlag = GUILayout.TextField(debugFlag);

        if (GUILayout.Button("Add Flag"))
        {
            AddFlag();
        }

        GUILayout.Space(20);

        GUILayout.Label("Flags");

        foreach (var flag in roundManager.State.GetFlags())
        {
            GUILayout.Label(flag);
        }

        GUILayout.Space(20);

        GUILayout.Label("Story Events");

        GUILayout.Label(
            $"Event Count : {storyManager.StoryEvents.Count}");

        foreach (var storyEvent in storyManager.StoryEvents)
        {
            if (GUILayout.Button(storyEvent.DisplayName))
            {
                storyManager.DebugExecute(
                    storyEvent,
                    roundManager.State);
            }
        }

        GUILayout.Label(
    $"Has Note : {roundManager.CurrentRound.HasNote}");

        GUILayout.Label(
            $"Command Revealed : {roundManager.CurrentRound.IsCommandRevealed}");

        GUILayout.Space(20);

        GUILayout.Label("Note Debug");
        if (GUILayout.Button("Spawn Note"))
        {
            roundManager.SpawnNote();
        }
        if (GUILayout.Button("Read Note"))
        {
            roundManager.RevealCommand();
        }
        if (GUILayout.Button("Hide Command"))
        {
            roundManager.HideCommand();
        }
        if (GUILayout.Button("Remove Note"))
        {
            roundManager.RemoveNote();
        }

        GUILayout.EndScrollView();

        GUILayout.EndArea();
    }
}