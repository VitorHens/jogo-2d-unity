using UnityEngine;

public class Dropar : MonoBehaviour {
    public GameObject item;
    public int itemDropRate = 100, itemMinDrop = 1, itemMaxDrop = 1;
    public void Soltar() {
        if (!item || Random.Range(0,100) >= itemDropRate) return;
        int quantidade = Random.Range(itemMinDrop, itemMaxDrop + 1);
        for (int i = 0; i < quantidade; i++) {
            GameObject orb = Instantiate(item, transform.position + Vector3.right * i, Quaternion.identity) as GameObject;
            orb.AddComponent<Orbe>();
        }
    }
}
