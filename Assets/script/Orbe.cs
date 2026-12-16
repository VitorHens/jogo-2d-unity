using UnityEngine;

public class Orbe : MonoBehaviour {
    void Update() {
        Personagem p = Personagem.atual;
        if (!p || Vector2.Distance(transform.position,p.transform.position) > 1.6f) return;
        p.Curar();
        Destroy(gameObject);
    }
}
