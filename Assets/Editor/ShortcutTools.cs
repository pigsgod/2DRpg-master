using UnityEditor;
using UnityEditor.SceneManagement;

public class ShortcutTools : Editor {


    private static string LoadScene = "Assets/Scenes/LoadScene.unity";
    private static string MainScene = "Assets/Scenes/MainScene.unity";
    private static string FightScene = "Assets/Scenes/FightScene.unity";

    // EditorApplication.isPlaying = true;
    // % ctrl &alt #shift
    [MenuItem("快捷操作/打开场景/LoadScene %&1")]
    public static void OpenLoadScene() {
        EditorSceneManager.OpenScene(LoadScene);
    }
    [MenuItem("快捷操作/打开场景/MainScene %&2")]
    public static void OpenMainScene() {
        EditorSceneManager.OpenScene(MainScene);
    }
    [MenuItem("快捷操作/打开场景/FightScene %&3")]
    public static void OpenFightScene() {
        EditorSceneManager.OpenScene(FightScene);
    }
    
    [MenuItem("快捷操作/打开场景/_Start %&F")]
    public static void _Start() {
        // EditorSceneManager.OpenScene(LoadScene);
        EditorApplication.isPlaying = !EditorApplication.isPlaying;
    }
}