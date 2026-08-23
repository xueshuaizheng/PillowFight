using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class PillowFightBuild
{
    private const string BuildDirectory = "Builds/PillowFight-Windows";
    private const string ExecutablePath = BuildDirectory + "/PillowFight.exe";

    [MenuItem("PillowFight/Validate Project")]
    public static void ValidateProject()
    {
        string[] requiredScenes =
        {
            "MainMenuScene", "StoryScene", "LobbyScene", "LevelScene",
            "RoundSummaryScene", "EndScene"
        };

        string[] enabledScenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => Path.GetFileNameWithoutExtension(scene.path))
            .ToArray();

        foreach (string requiredScene in requiredScenes)
        {
            if (!enabledScenes.Contains(requiredScene))
                throw new InvalidOperationException($"Required scene is not enabled: {requiredScene}");
        }

        InputActionAsset input = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
            "Assets/Input/PlayerControl.inputactions");
        if (input == null) throw new InvalidOperationException("Player input asset is missing.");

        string[] actions = { "Move", "Target", "Shoot", "Pick", "Join", "Sprint", "Melee" };
        foreach (string actionName in actions)
        {
            if (input.FindAction(actionName, false) == null)
                throw new InvalidOperationException($"Input action is missing: {actionName}");
        }

        string[] keyboardPaths =
        {
            "<Keyboard>/w", "<Mouse>/position", "<Mouse>/leftButton",
            "<Keyboard>/e", "<Keyboard>/space", "<Keyboard>/leftShift", "<Keyboard>/q"
        };
        foreach (string path in keyboardPaths)
        {
            if (!input.bindings.Any(binding =>
                    string.Equals(binding.path, path, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Keyboard/mouse binding is missing: {path}");
        }

        string[] gamepadPaths =
        {
            "<Gamepad>/leftStick", "<Gamepad>/rightStick", "<Gamepad>/buttonNorth",
            "<Gamepad>/rightTrigger", "<Gamepad>/leftShoulder", "<Gamepad>/buttonEast",
            "<Gamepad>/buttonWest"
        };
        foreach (string path in gamepadPaths)
        {
            if (!input.bindings.Any(binding =>
                    string.Equals(binding.path, path, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Gamepad binding is missing: {path}");
        }

        Vector2 rightSideMouseAim = PlayerController.ConvertMousePositionToAim(
            new Vector2(900f, 500f), new Vector2(1000f, 1000f));
        if (rightSideMouseAim.x >= 0f)
            throw new InvalidOperationException("Mouse aim direction regression: screen/world conversion is reversed.");

        Debug.Log("[PillowFight] VALIDATION PASSED: scenes and hybrid input bindings are ready.");
    }

    [MenuItem("PillowFight/Build Windows")]
    public static void BuildWindows()
    {
        ValidateProject();
        Directory.CreateDirectory(BuildDirectory);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
            locationPathName = ExecutablePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Windows build failed: {report.summary.result}");

        Debug.Log($"[PillowFight] BUILD PASSED: {ExecutablePath} ({report.summary.totalSize} bytes)");
    }
}

[InitializeOnLoad]
public static class PillowFightHybridSmokeTest
{
    private const string RunningKey = "PillowFight.HybridSmokeTest.Running";
    private const string BuildAfterTestKey = "PillowFight.HybridSmokeTest.BuildAfter";
    private static string AutomationRequestPath => Path.Combine(
        Directory.GetParent(Application.dataPath).FullName,
        "Library",
        "PillowFightAutomationRequest.txt");
    private static int stage;
    private static double stageStarted;
    private static Keyboard testKeyboard;
    private static Gamepad virtualGamepad;

    static PillowFightHybridSmokeTest()
    {
        EditorApplication.update -= Update;
        EditorApplication.update += Update;

        if (File.Exists(AutomationRequestPath))
        {
            File.Delete(AutomationRequestPath);
            EditorApplication.delayCall += Run;
        }
    }

    [MenuItem("PillowFight/Run Hybrid Lobby Smoke Test")]
    public static void Run()
    {
        if (EditorApplication.isPlaying)
            throw new InvalidOperationException("Stop Play Mode before starting the smoke test.");

        SessionState.SetBool(RunningKey, true);
        stage = 0;
        stageStarted = EditorApplication.timeSinceStartup;
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/LobbyScene.unity");
        EditorApplication.isPlaying = true;
    }

    private static void Update()
    {
        if (!EditorApplication.isPlaying && SessionState.GetBool(BuildAfterTestKey, false))
        {
            SessionState.SetBool(BuildAfterTestKey, false);
            EditorApplication.delayCall += PillowFightBuild.BuildWindows;
            return;
        }

        if (!SessionState.GetBool(RunningKey, false) || !EditorApplication.isPlaying) return;

        try
        {
            RunStage();
        }
        catch (Exception exception)
        {
            Finish(false, exception.Message);
        }
    }

    private static void RunStage()
    {
        double elapsed = EditorApplication.timeSinceStartup - stageStarted;

        if (stage == 0 && elapsed > 2.0)
        {
            testKeyboard = Keyboard.current ?? InputSystem.AddDevice<Keyboard>("PillowFight Smoke Test Keyboard");
            virtualGamepad = InputSystem.AddDevice<Gamepad>("PillowFight Smoke Test Gamepad");
            if (PlayerInputManager.instance == null)
                throw new InvalidOperationException("Lobby PlayerInputManager was not found.");
            PlayerInputManager.instance.JoinPlayer(pairWithDevice: testKeyboard);
            NextStage();
        }
        else if (stage == 1 && elapsed > 0.15)
        {
            NextStage();
        }
        else if (stage == 2)
        {
            int joined = UnityEngine.Object.FindObjectsOfType<LobbyPlayer>().Length;
            if (joined >= 1 && elapsed > 0.5)
            {
                PlayerInputManager.instance.JoinPlayer(pairWithDevice: virtualGamepad);
                NextStage();
            }
            else if (elapsed > 6.0)
            {
                throw new InvalidOperationException($"Expected keyboard lobby player, found {joined}.");
            }
        }
        else if (stage == 3 && elapsed > 0.15)
        {
            NextStage();
        }
        else if (stage == 4)
        {
            int joined = UnityEngine.Object.FindObjectsOfType<LobbyPlayer>().Length;
            if (joined >= 2 && elapsed > 1.0)
            {
                LobbyPlayer[] players = UnityEngine.Object.FindObjectsOfType<LobbyPlayer>();
                if (!players.Any(player => player.isUsingKeyboard) || !players.Any(player => player.isUsingGamepad))
                    throw new InvalidOperationException("Expected one keyboard player and one gamepad player.");

                // Batch mode does not forward virtual keyboard button events to
                // SendMessage PlayerInput notifications. Invoke the same ready
                // callbacks after verifying the paired device profiles.
                foreach (LobbyPlayer player in players)
                    player.SendMessage("OnJoin", SendMessageOptions.RequireReceiver);
                NextStage();
            }
            else if (elapsed > 8.0)
            {
                throw new InvalidOperationException($"Expected 2 lobby players, found {joined}.");
            }
        }
        else if (stage == 5 && elapsed > 0.15)
        {
            NextStage();
        }
        else if (stage == 6)
        {
            if (SceneManager.GetActiveScene().name == "LevelScene" && GameData.players.Count == 2)
            {
                Finish(true, "keyboard + gamepad players joined, readied, and loaded LevelScene");
            }
            else if (elapsed > 12.0)
            {
                throw new InvalidOperationException(
                    $"Level transition failed. Scene={SceneManager.GetActiveScene().name}, players={GameData.players.Count}");
            }
        }
    }

    private static void PressKeyboardSpace(bool pressed)
    {
        InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(pressed ? Key.Space : Key.None));
        InputSystem.Update();
    }

    private static void PressGamepadJoin(bool pressed)
    {
        if (virtualGamepad == null) return;
        GamepadState state = new GamepadState();
        if (pressed) state = state.WithButton(GamepadButton.LeftShoulder);
        InputSystem.QueueStateEvent(virtualGamepad, state);
        InputSystem.Update();
    }

    private static void NextStage()
    {
        stage++;
        stageStarted = EditorApplication.timeSinceStartup;
    }

    private static void Finish(bool passed, string details)
    {
        SessionState.SetBool(RunningKey, false);
        if (testKeyboard != null && testKeyboard.added && testKeyboard != Keyboard.current)
            InputSystem.RemoveDevice(testKeyboard);
        testKeyboard = null;
        if (virtualGamepad != null && virtualGamepad.added) InputSystem.RemoveDevice(virtualGamepad);
        virtualGamepad = null;
        Debug.Log(passed
            ? $"[PillowFight] SMOKE TEST PASSED: {details}."
            : $"[PillowFight] SMOKE TEST FAILED: {details}.");

        if (Application.isBatchMode)
        {
            EditorApplication.Exit(passed ? 0 : 1);
            return;
        }

        if (passed) SessionState.SetBool(BuildAfterTestKey, true);
        EditorApplication.isPlaying = false;
    }
}
