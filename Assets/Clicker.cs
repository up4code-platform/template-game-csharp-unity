using UnityEngine;

public class Clicker : MonoBehaviour
{
    int clicks;

    // Adds the clicker to the scene that starts, so the project needs no scene of its own
    [RuntimeInitializeOnLoadMethod]
    static void Create() => new GameObject("Clicker").AddComponent<Clicker>();

    void OnGUI()
    {
        GUI.skin.button.fontSize = 32;
        if (GUILayout.Button($"You clicked {clicks} times")) clicks++;
    }
}
