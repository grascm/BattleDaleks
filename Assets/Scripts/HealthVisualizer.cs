using UnityEngine;
using UnityEngine.UI;

using static UnityEditor.Experimental.GraphView.GraphView;

public class HealthVisualizer : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Image[] hpBars;
    [SerializeField] private RectTransform[] hpBarPoses;
    private AliveObject[] _players;

    private void Start()
    {
        var players = GameObject.FindGameObjectsWithTag("Player");
        _players = new AliveObject[players.Length];
        for(var i = 0; i < players.Length; i++)
        {
            _players[i] = players[i].GetComponent<AliveObject>();
        }

    }

    private void Update()
    {
        for (var i = 0; i < _players.Length; i++)
        {
            if (_players[i] == null)
            {
                hpBarPoses[i].position = new Vector3(0.0f, 15.0f, 0.0f);
                continue;
            }

            var currentHealth = _players[i].CurrentHealthPoints / _players[i].MaxHealthPoints;
            hpBars[i].fillAmount = currentHealth;
            if (currentHealth > 0.0f)
            {
                hpBarPoses[i].position = _players[i].transform.position + new Vector3(0.0f, 1.0f, 0.0f);
            }
            else
            {
                hpBarPoses[i].position = new Vector3(0.0f, 15.0f, 0.0f);
            }
        }
    }
}
