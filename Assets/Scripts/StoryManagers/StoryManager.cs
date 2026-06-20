using System.Collections.Generic;
using UnityEngine;

public class StoryManager : MonoBehaviour
{
    [SerializeField]
    private List<StoryEventData> storyEvents;

    private HashSet<string> executedEvents = new();

    public IReadOnlyList<StoryEventData>
    StoryEvents => storyEvents;

    public bool IsExecuted(string id)
    {
        return executedEvents.Contains(id);
    }
    public void CheckEvents(GameState state)
    {
        Debug.Log(
            $"[StoryManager] CheckEvents Step:{state.CurrentStep}");
        foreach (var storyEvent in storyEvents)
        {
            TryExecuteEvent(
                storyEvent,
                state);
        }
    }

    private void ExecuteStory(
    StoryEventData storyEvent,
    GameState state)
    {
        Debug.Log(
            $"[STORY] {storyEvent.DisplayName}");

        if (!string.IsNullOrEmpty(
            storyEvent.FlagToSet))
        {

            state.AddFlag(
                storyEvent.FlagToSet);
        }

        executedEvents.Add(
            storyEvent.Id);
    }

    public void DebugExecute(
    StoryEventData storyEvent,
    GameState state)
    {
        ExecuteStory(
            storyEvent,
            state);
    }
    private void CheckConditions(
    StoryEventData storyEvent,
    GameState state)
    {
        foreach (var condition
                in storyEvent.Conditions)
        {
            if (!condition.Check(state))
            {
                return;
            }
        }

        ExecuteStory(
            storyEvent,
            state);
    }

    private void TryExecuteEvent(
     StoryEventData storyEvent,
     GameState state)
    {
        Debug.Log(
            $"Checking : {storyEvent.DisplayName}");
        if (storyEvent.TriggerOnce)
        {
            if (executedEvents.Contains(
                storyEvent.Id))
            {
                Debug.Log(
                    $"Already Executed : {storyEvent.DisplayName}");
                return;
            }
        }
        foreach (var condition
            in storyEvent.Conditions)
        {
            bool result =
                condition.Check(state);

            Debug.Log(
                $"{condition.name} : {result}");

            if (!result)
            {
                return;
            }
        }
        CheckConditions(
            storyEvent,
            state);
    }
}