using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (MazeGameManager.Instance != null)
            {
                MazeGameManager.Instance.TriggerWin();
            }
        }
    }
}

