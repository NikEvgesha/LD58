using UnityEngine;

public class Fire : MonoBehaviour
{
    Collider area;
    void Awake() => area = GetComponent<Collider>();

    public bool Contains(Vector3 feet)
    {
        Vector3 point = feet + Vector3.up * .55f;
        return area && area.enabled && (area.ClosestPoint(point) - point).sqrMagnitude < .001f;
    }

    void OnTriggerEnter(Collider other) => Shelter(other);

    void OnTriggerStay(Collider other) => Shelter(other);

    void Shelter(Collider other)
    {
        if (!other.CompareTag("Player") || !G.PlayerStatManager || !Contains(other.transform.position)) return;
        if (G.PlayerStatManager.Refuge == this && G.PlayerStatManager.Fear == 0) return;
        G.PlayerStatManager.Refuge = this;
        G.PlayerStatManager.Fear = 0;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) Release();
    }

    void OnDisable() => Release();

    void Release()
    {
        if (G.PlayerStatManager && G.PlayerStatManager.Refuge == this)
            G.PlayerStatManager.Refuge = null;
    }
}
