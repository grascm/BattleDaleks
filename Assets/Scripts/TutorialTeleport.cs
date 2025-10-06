using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialTeleport : MonoBehaviour
{
    private static int _teleportedTargets = 0;
    void OnTriggerEnter2D(Collider2D other)
    {
        var aliveObject = other.GetComponentInParent<AliveObject>();
        if (aliveObject == null)
            return;

        Destroy(aliveObject.gameObject);
        _teleportedTargets++;

        if (_teleportedTargets >= GameParams.PlayersCount)
        {
            SceneManager.LoadScene("MainScene");
        }
    }
}
