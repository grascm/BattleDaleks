using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialTeleport : MonoBehaviour
{
    private static int _teleportedTargets = 0;
    void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(other.gameObject);
        _teleportedTargets++;

        if (_teleportedTargets >= GameParams.PlayersCount)
        {
            SceneManager.LoadScene("MainScene");
        }
    }
}
