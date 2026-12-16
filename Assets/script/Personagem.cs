using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class Personagem : MonoBehaviour {
    public float velocidadeHorizontalMax = 5f, velocidadeVerticalMax = 5f;
    public static Personagem atual;
    static HashSet<string> concluidas = new HashSet<string>();
    static Vector3 retorno;
    static bool voltando;
    int vida = 5;
    float imune, proximo;
    Animator anim;
    SpriteRenderer imagem;
    mudarsena perto;
    string cena;
    bool saindo;

    public static void Reiniciar() {
        concluidas.Clear();
        voltando = false;
        if (atual) Destroy(atual.gameObject);
        atual = null;
    }
    void Awake() {
        if (atual && atual != this) { Destroy(gameObject); return; }
        atual = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        anim = GetComponent<Animator>();
        imagem = GetComponent<SpriteRenderer>();
        if (imagem) imagem.sortingOrder = 100;
        SceneManager.sceneLoaded += Entrou;
    }
    void OnDestroy() { SceneManager.sceneLoaded -= Entrou; }
    void Entrou(Scene nova, LoadSceneMode modo) {
        cena = nova.name;
        saindo = false;
        perto = null;
        imune = Time.time + 1f;
        if (cena == "projeto segundo bi" && voltando) {
            transform.position = retorno;
            voltando = false;
        }
    }
    public void Curar() { vida = Mathf.Min(5,vida+1); }
    public void Dano() {
        if (Time.time < imune || saindo) return;
        imune = Time.time + 1f;
        if (--vida <= 0) Menu();
    }
    void Menu() {
        saindo = true;
        Reiniciar();
        SceneManager.LoadScene("menu");
    }
    void Mapa() {
        saindo = true;
        voltando = true;
        SceneManager.LoadScene("projeto segundo bi");
    }
    void Update() {
        if (saindo || !Camera.main) return;
        bool mapa = cena == "projeto segundo bi";
        if (Input.GetKeyDown(KeyCode.Escape)) {
            if (mapa) Menu(); else Mapa();
            return;
        }
        Vector2 dir = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")),1f);
        transform.position += new Vector3(dir.x * velocidadeHorizontalMax,dir.y * velocidadeVerticalMax,0) * Time.deltaTime;
        if (anim) anim.SetBool("correndo",dir.sqrMagnitude > 0);
        if (imagem) {
            if (dir.x != 0) imagem.flipX = dir.x < 0;
            imagem.color = Time.time < imune ? Color.cyan : Color.white;
        }
        Camera cam = Camera.main;
        Vector3 pos = transform.position;
        if (mapa) {
            cam.orthographicSize = Mathf.Max(6f,cam.orthographicSize);
            cam.transform.position = new Vector3(pos.x,pos.y,cam.transform.position.z);
        } else {
            Vector3 v = cam.WorldToViewportPoint(pos);
            v.x = Mathf.Clamp(v.x,.03f,.97f);
            v.y = Mathf.Clamp(v.y,.05f,.95f);
            transform.position = cam.ViewportToWorldPoint(v);
            Inimigo01[] inimigos = FindObjectsOfType<Inimigo01>();
            if (inimigos.Length == 0 && concluidas.Add(cena)) Curar();
            if (Time.time >= proximo && Input.GetKey(KeyCode.Space)) {
                proximo = Time.time + .35f;
                foreach (Inimigo01 alvo in inimigos)
                    if (Vector2.Distance(pos,alvo.transform.position) < 3f) alvo.Atingir();
            }
        }
        perto = null;
        float distancia = 3f;
        foreach (mudarsena portal in FindObjectsOfType<mudarsena>()) {
            float d = Vector2.Distance(pos,portal.transform.position);
            if (d < distancia) { perto = portal; distancia = d; }
        }
        if (perto && Input.GetKeyDown(KeyCode.E)) {
            if (!mapa) { Mapa(); return; }
            retorno = pos;
            saindo = true;
            SceneManager.LoadScene(perto.Destino());
        }
    }
    void OnGUI() {
        if (saindo) return;
        bool mapa = cena == "projeto segundo bi";
        string aviso = mapa ? "WASD ou setas para andar   |   Esc: menu" : "Espaço: ação próxima   |   Esc: voltar";
        if (perto) aviso = "E: entrar em " + perto.Destino();
        else if (!mapa && concluidas.Contains(cena)) aviso = "Fase concluída! Esc para voltar ao mapa.";
        else if (mapa && concluidas.Count == 4) aviso = "Você completou as quatro fases! Esc: menu";
        GUI.Box(new Rect(10,10,Mathf.Min(440,Screen.width-20),52),
            "Vida: " + vida + "/5    |    Fases: " + concluidas.Count + "/4\n" + aviso);
        if (!mapa || !Camera.main) return;
        foreach (mudarsena portal in FindObjectsOfType<mudarsena>()) {
            Vector3 v = Camera.main.WorldToScreenPoint(portal.transform.position);
            GUI.Box(new Rect(Mathf.Clamp(v.x-65,0,Screen.width-130),Mathf.Clamp(Screen.height-v.y-28,70,Screen.height-26),130,24),
                (concluidas.Contains(portal.Destino()) ? "+ " : "") + portal.Destino());
        }
    }
}
