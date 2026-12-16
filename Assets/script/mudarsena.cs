using UnityEngine;
using UnityEngine.SceneManagement;

public class mudarsena : MonoBehaviour {
    public string Destino() {
        switch (gameObject.tag) {
            case "flore": return "FlorestaInimgos";
            case "caverna": return "Boss01";
            case "caverna1": return "Boss02";
            case "caste": return "Boss03";
            default: return "projeto segundo bi";
        }
    }
    void Start() {
        string cena = SceneManager.GetActiveScene().name;
        if (cena == "projeto segundo bi" || Personagem.atual == null) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        cam.orthographicSize = Mathf.Max(cam.orthographicSize, 29f / cam.aspect);
        Personagem.atual.transform.position = cam.ViewportToWorldPoint(new Vector3(.22f,.5f,-cam.transform.position.z));
        if (cena.StartsWith("Boss")) {
            foreach (Animator a in FindObjectsOfType<Animator>()) {
                if (!a.name.StartsWith("Idle_0") || a.GetComponent<Inimigo01>()) continue;
                a.gameObject.AddComponent<Inimigo01>().vida = 6;
            }
        }
    }
}
