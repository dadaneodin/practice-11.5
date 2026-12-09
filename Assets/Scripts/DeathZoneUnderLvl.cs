using UnityEngine;

public class DeathZoneUnderLvl : MonoBehaviour
{
    public GameObject player;
    public ParticleSystem particleSystema;

    void ShowLoseScreen()
    {
        if (MazeGameManager.Instance != null)
        {
            MazeGameManager.Instance.TriggerLose();
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (player != null) player.SetActive(false);
            if (particleSystema != null) particleSystema.Play();

            Invoke("ShowLoseScreen", 0.8f);
        }
    }
}

