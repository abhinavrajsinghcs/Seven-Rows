using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void Quit()
    {
#if UNITY_EDITOR
        // Only runs in Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Runs in PC / Android / iOS build
        Application.Quit();
#endif
    }
}
