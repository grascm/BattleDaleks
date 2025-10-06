using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerInputManager inputManager;
    [SerializeField] private GameObject dalekControllerPrefab;
    [SerializeField] private GameObject dalekPrefab;
    [SerializeField, LayerSelector] private List<int> teamLayers;
    [SerializeField] private bool spawnForward;

    private void Awake()
    {
        Assert.IsTrue(teamLayers.Count >= GameParams.PlayersCount);
        SetupPlayers();
    }

    private void SetupPlayers()
    {
        Vector3 dalekPosition = new Vector3(0.0f, 10.0f, 0.0f);
        Quaternion dalekRotation =  Quaternion.Euler(0.0f, 0.0f, (spawnForward ? 180.0f : 0.0f));
        Quaternion playerStep = Quaternion.Euler(0.0f, 0.0f, -60.0f);

        for (int i = 0; i < GameParams.PlayerInputs.Count; i++)
        {
            var dalekObject = Instantiate(dalekPrefab, dalekPosition, dalekRotation);
            dalekPosition = playerStep * dalekPosition;
            dalekRotation = playerStep * dalekRotation;

            SetLayerRecursively(dalekObject, teamLayers[i]);
            Weapon weapon = dalekObject.GetComponent<Weapon>();
            weapon.SetMyTeamLayer(teamLayers[i]);
            Dalek dalek = dalekObject.GetComponent<Dalek>();

            var playerInput = PlayerInput.Instantiate(dalekControllerPrefab, playerIndex: i, splitScreenIndex: -1,
                controlScheme: null, pairWithDevice: GameParams.PlayerInputs[i]);
            var inputProcessor = playerInput.gameObject.GetComponent<DalekInputProcessor>();
            inputProcessor.dalek = dalek;

            dalek.SetColor(GameParams.PlayerColors[i]);
            dalek.PlayerIndex = i;
        }
    }

    void SetLayerRecursively(GameObject obj, int newLayer)
    {
        obj.layer = newLayer;

        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }
}
