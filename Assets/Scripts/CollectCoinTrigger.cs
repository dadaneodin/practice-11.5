using UnityEngine;

public class CollectCoinTrigger : MonoBehaviour
{
    public ParticleSystem particleSystema;
    private bool isCollected = false;

    void OnTriggerEnter(Collider other)
    {
        if (!isCollected && other.CompareTag("Player"))
        {
            isCollected = true;

            if (MazeGameManager.Instance != null)
            {
                MazeGameManager.Instance.AddCoin();
            }

            if (particleSystema != null)
            {
                particleSystema.Play();
            }

            Destroy(gameObject, 0.2f);
        }
    }
}

