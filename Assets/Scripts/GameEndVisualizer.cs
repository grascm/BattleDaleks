using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameEndVisualizer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI winnerValue;
    [SerializeField] private Button newGameButton;

    private void Start()
    {
        if (GameParams.LastWinner == -1)
            return;

        winnerValue.text = GameParams.PlayerColorNames[GameParams.LastWinner];
        winnerValue.color = GameParams.PlayerColors[GameParams.LastWinner];
    }

    public void OnNewGameRequested()
    {
        SceneManager.LoadScene("TutorialScene");
    }
}
