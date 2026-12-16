using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Zenject;

public sealed class GameplayInterface : MonoBehaviour
{
    private PlayerHealth _health;
    private WeaponInventory _inventory;
    private bool _started;
    private bool _paused;
    private bool _playerDead;
    private bool _levelComplete;
    private float _nextEnemyCheck;
    private GameObject _crosshair;
    private float _layoutWidth;
    private float _layoutHeight;

    [Inject]
    private void Construct(PlayerHealth health, WeaponInventory inventory)
    {
        _health = health;
        _inventory = inventory;
    }

    private void OnEnable()
    {
        if (_health != null)
        {
            _health.Died += OnPlayerDied;
        }
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Died -= OnPlayerDied;
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Start()
    {
        if (_health != null)
        {
            _health.Died += OnPlayerDied;
        }

        _crosshair = GameObject.Find("Canvas/Crosshair");
        Time.timeScale = 0f;
        ShowCursor(true);
        SetCrosshair(false);
    }

    private void Update()
    {
        if (_started && !_playerDead && !_levelComplete && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            _paused = !_paused;
            Time.timeScale = _paused ? 0f : 1f;
            ShowCursor(_paused);
            SetCrosshair(!_paused);
        }

        if (_started && !_playerDead && !_levelComplete && Time.unscaledTime >= _nextEnemyCheck)
        {
            _nextEnemyCheck = Time.unscaledTime + 0.5f;
            if (Object.FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None).Length == 0)
            {
                _levelComplete = true;
                Time.timeScale = 0f;
                ShowCursor(true);
                SetCrosshair(false);
            }
        }
    }

    private void OnGUI()
    {
        // Keep the layout authored at 1080p while scaling it uniformly to the actual Game view.
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        _layoutWidth = Screen.width / scale;
        _layoutHeight = Screen.height / scale;

        DrawHud();

        if (!_started)
        {
            DrawMenu(SceneManager.GetActiveScene().name, "Start", StartGame);
        }
        else if (_playerDead)
        {
            DrawMenu("YOU DIED", "RESTART", RestartLevel);
        }
        else if (_levelComplete)
        {
            string nextButton = SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings
                ? "NEXT LEVEL"
                : "RETURN TO TITLE";
            DrawMenu("LEVEL CLEARED", nextButton, LoadNextLevel);
        }
        else if (_paused)
        {
            DrawMenu("PAUSED", "RESUME", ResumeGame);
        }

        GUI.matrix = previousMatrix;
    }

    private void DrawHud()
    {
        if (!_started)
        {
            return;
        }

        WeaponConfig weapon = _inventory != null ? _inventory.CurrentWeapon : null;
        int ammo = weapon != null ? _inventory.GetAmmo(weapon.Ammo) : 0;

        GUIStyle hudStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 30,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };

        GUI.Label(new Rect(24, _layoutHeight - 72, 420, 44),
            $"HEALTH  {(_health != null ? _health.Current : 0):0}", hudStyle);
        GUI.Label(new Rect(_layoutWidth - 450, _layoutHeight - 72, 426, 44),
            weapon != null ? $"{weapon.DisplayName.ToUpper()}  {ammo}" : "NO WEAPON", hudStyle);
    }

    private void DrawMenu(string title, string buttonText, System.Action buttonAction)
    {
        float width = 560f;
        float height = 280f;
        Rect panel = new Rect((_layoutWidth - width) * 0.5f, (_layoutHeight - height) * 0.5f, width, height);

        GUI.color = new Color(0.04f, 0.05f, 0.07f, 0.94f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 42,
            fontStyle = FontStyle.Bold,
            wordWrap = false,
            normal = { textColor = new Color(0.85f, 0.16f, 0.1f) }
        };
        GUI.Label(new Rect(panel.x + 20, panel.y + 22, panel.width - 40, 68), title, titleStyle);

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 30,
            fontStyle = FontStyle.Bold
        };

        if (GUI.Button(new Rect(panel.x + 70, panel.y + 110, panel.width - 140, 58), buttonText, buttonStyle))
        {
            buttonAction();
        }

        if (!_started || _playerDead || _levelComplete)
        {
            if (GUI.Button(new Rect(panel.x + 70, panel.y + 184, panel.width - 140, 48), "QUIT", buttonStyle))
            {
                QuitGame();
            }
        }
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void StartGame()
    {
        _started = true;
        _paused = false;
        Time.timeScale = 1f;
        ShowCursor(false);
        SetCrosshair(true);
    }

    private void ResumeGame()
    {
        _paused = false;
        Time.timeScale = 1f;
        ShowCursor(false);
        SetCrosshair(true);
    }

    private void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void LoadNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextIndex);
            return;
        }

        Time.timeScale = 0f;
        SceneManager.LoadScene(0);
    }

    private void OnPlayerDied()
    {
        _playerDead = true;
        Time.timeScale = 0f;
        ShowCursor(true);
        SetCrosshair(false);
    }

    private void ShowCursor(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void SetCrosshair(bool visible)
    {
        if (_crosshair != null)
        {
            _crosshair.SetActive(visible);
        }
    }
}
