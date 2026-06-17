using UnityEditor;
using UnityEngine;

public class RoundBuilderWindow : EditorWindow
{
    private ZoneData selectedZone;

    private EnvironmentData selectedEnvironment;

    private CommandData selectedCommand;

    private AnomalyData selectedAnomaly;

    [MenuItem("Tools/Round Builder")]
    public static void Open()
    {
        GetWindow<RoundBuilderWindow>(
            "Round Builder");
    }



    private void DrawZoneSelection()
    {
        GUILayout.Label(
            "Zone",
            EditorStyles.boldLabel);

        selectedZone =
            (ZoneData)EditorGUILayout.ObjectField(
                selectedZone,
                typeof(ZoneData),
                false);
    }

    private void DrawEnvironmentSelection()
    {
        if (selectedZone == null)
            return;

        GUILayout.Space(10);

        GUILayout.Label(
            "Environment",
            EditorStyles.boldLabel);

        foreach (var env in selectedZone.Environments)
        {
            if (GUILayout.Button(env.DisplayName))
            {
                selectedEnvironment = env;
            }
        }

        if (selectedEnvironment != null)
        {
            GUILayout.Label(
                $"Selected : {selectedEnvironment.DisplayName}");
        }
    }

    private void DrawCommandSelection()
    {
        if (selectedEnvironment == null)
            return;

        GUILayout.Space(10);

        GUILayout.Label(
            "Command",
            EditorStyles.boldLabel);

        foreach (var cmd in selectedEnvironment.AvailableCommands)
        {
            if (GUILayout.Button(cmd.DisplayName))
            {
                selectedCommand = cmd;
            }
        }

        if (selectedCommand != null)
        {
            GUILayout.Label(
                $"Selected : {selectedCommand.DisplayName}");
        }
    }

    private void DrawAnomalySelection()
    {
        if (selectedEnvironment == null)
            return;

        GUILayout.Space(10);

        GUILayout.Label(
            "Anomaly",
            EditorStyles.boldLabel);

        if (GUILayout.Button("None"))
        {
            selectedAnomaly = null;
        }

        foreach (var anomaly
                 in selectedEnvironment.AvailableAnomalies)
        {
            if (GUILayout.Button(
                    anomaly.DisplayName))
            {
                selectedAnomaly = anomaly;
            }
        }

        GUILayout.Label(
            selectedAnomaly == null
                ? "Selected : None"
                : $"Selected : {selectedAnomaly.DisplayName}");
    }

    private void DrawGenerateButton()
    {
        GUILayout.Space(20);

        GUI.backgroundColor = Color.green;

        if (GUILayout.Button(
                "GENERATE ROUND",
                GUILayout.Height(40)))
        {
            GenerateRound();
        }

        GUI.backgroundColor = Color.white;
    }

    private void GenerateRound()
    {
        RoundManager manager =
            FindFirstObjectByType<RoundManager>();

        if (manager == null)
        {
            Debug.LogError(
                "RoundManager not found");

            return;
        }

        if (selectedEnvironment == null ||
            selectedCommand == null)
        {
            Debug.LogError(
                "Environment or Command not selected");

            return;
        }

        manager.DebugStartRound(
            selectedEnvironment,
            selectedCommand,
            selectedAnomaly);

        Debug.Log(
            "Debug Round Generated");
    }

    private void OnGUI()
    {
        DrawZoneSelection();

        DrawEnvironmentSelection();

        DrawCommandSelection();

        DrawAnomalySelection();

        DrawGenerateButton();
    }
}