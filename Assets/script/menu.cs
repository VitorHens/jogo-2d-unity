using UnityEngine;
using UnityEngine.SceneManagement;

public class menu : MonoBehaviour {
    bool aberto;

    void Start() {
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);
    }
    public void start() {
        Personagem.Reiniciar();
        SceneManager.LoadScene("projeto segundo bi");
    }
    public void quit() { Application.Quit(); }
    public void settings() { aberto = !aberto; }
    void Update() {
        if (Input.GetKeyDown(KeyCode.Return)) start();
        if (Input.GetKeyDown(KeyCode.Escape)) aberto = false;
    }
    void OnGUI() {
        if (!aberto) return;
        GUILayout.BeginArea(new Rect(12,12,220,100), GUI.skin.box);
        GUILayout.Label("Volume");
        float v = GUILayout.HorizontalSlider(AudioListener.volume,0f,1f);
        if (v != AudioListener.volume) { AudioListener.volume = v; PlayerPrefs.SetFloat("volume",v); }
        if (GUILayout.Button("Fechar")) aberto = false;
        GUILayout.EndArea();
    }
}
