using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MainMenuController : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnGUI()
    {
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        float layoutWidth = Screen.width / scale;
        float layoutHeight = Screen.height / scale;
        const float width = 560f;
        const float height = 280f;
        Rect panel = new Rect((layoutWidth - width) * 0.5f, (layoutHeight - height) * 0.5f, width, height);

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
        GUI.Label(new Rect(panel.x + 20, panel.y + 22, panel.width - 40, 68), "MAIN MENU", titleStyle);

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 30,
            fontStyle = FontStyle.Bold
        };

        if (GUI.Button(new Rect(panel.x + 70, panel.y + 110, panel.width - 140, 58), "START", buttonStyle))
        {
            Play();
        }

        if (GUI.Button(new Rect(panel.x + 70, panel.y + 184, panel.width - 140, 48), "QUIT", buttonStyle))
        {
            Quit();
        }

        GUI.matrix = previousMatrix;
    }

    public void Play()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Tutorial");
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
