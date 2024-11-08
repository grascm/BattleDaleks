using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private List<Dalek> daleks;
    private int _playerNum;

    private void OnPlayerJoined(PlayerInput input)
    {
        var dalek = daleks[_playerNum++];
        var dalekInputProcessor = input.gameObject.GetComponent<DalekInputProcessor>();
        dalekInputProcessor.dalek = dalek;
    }
}
