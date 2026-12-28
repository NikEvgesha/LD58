using UnityEngine;

public class GameEndArea : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && G.CanPlay)
            G.Game.OnGameEnd(true);
    }
}
