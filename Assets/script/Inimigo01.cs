using UnityEngine;

public class Inimigo01 : MonoBehaviour {
    public int vida = 3;
    void Start() {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb) rb.simulated = false;
    }
    void Update() {
        Personagem p = Personagem.atual;
        if (!p || vida <= 0) return;
        Vector3 alvo = p.transform.position;
        alvo.z = transform.position.z;
        transform.position = Vector3.MoveTowards(transform.position, alvo, 1.45f * Time.deltaTime);
        if (Vector3.Distance(transform.position, alvo) < 1.2f) p.Dano();
    }
    public void Atingir() {
        if (--vida > 0) return;
        Dropar drop = GetComponent<Dropar>();
        if (drop) drop.Soltar();
        Destroy(gameObject);
    }
}
