using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamepadManager : MonoBehaviour
{
    [SerializeField] private InputActionProperty joinAction;

    [SerializeField] private TextMeshProUGUI playerCountPrompt;
    [SerializeField] private Slider playerCountSlider;
    [SerializeField] private TextMeshProUGUI playerCountValue;
    [SerializeField] private Button nextButton;

    [SerializeField] private RectTransform arrow;    
    [SerializeField] private TextMeshProUGUI nextGamepadPrompt;
    [SerializeField] private TMP_Dropdown dropdown;

    private void Start()
    {
        joinAction.action.performed += OnJoinGameRequested;
        playerCountSlider.maxValue = GameParams.MaxPlayersCount;
        playerCountSlider.value = playerCountSlider.maxValue;
    }

    public void OnPlayerCountSelected()
    {
        GameParams.PlayersCount = (int)playerCountSlider.value;

        playerCountPrompt.gameObject.SetActive(false);
        playerCountSlider.gameObject.SetActive(false);
        playerCountValue.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);

        arrow.gameObject.SetActive(true);
        ShowNextGamepadPrompt();
    }

    public void OnPlayerCountSliderMoved()
    {
        int count = (int)playerCountSlider.value;
        playerCountValue.SetText(count.ToString());
    }


    private void OnJoinGameRequested(InputAction.CallbackContext ctx)
    {
        // if (GameParams.PlayerInputs.Contains(ctx.control.device)) return;

        GameParams.PlayerInputs.Add(ctx.control.device);
        joinAction.action.Disable();
        ShowColorPrompt();
    }

    public void OnColorSelected()
    {
        if (dropdown.value == 0) return;
        GameParams.PlayerColors.Add(dropdown.options[dropdown.value].color);
        GameParams.PlayerColorNames.Add(dropdown.options[dropdown.value].text);

        if (GameParams.PlayerColors.Count < GameParams.PlayersCount)
        {
            ShowNextGamepadPrompt();
        }
        else
        {
            SceneManager.LoadScene("TutorialScene");
        }
    }

    private void ShowNextGamepadPrompt()
    {
        joinAction.action.Enable();

        dropdown.gameObject.SetActive(false);
        nextGamepadPrompt.gameObject.SetActive(true);
        arrow.localRotation = Quaternion.Euler(new Vector3(0, 0, -60.0f * GameParams.PlayerInputs.Count));
    }

    private void ShowColorPrompt()
    {
        nextGamepadPrompt.gameObject.SetActive(false);
        
        dropdown.options.Clear();
        dropdown.options.Add(new TMP_Dropdown.OptionData(GameParams.ColorPrompt));
        for(int i = 0; i < GameParams.ColorVariantNames.Length; i++)
        {
            if (GameParams.PlayerColors.Contains(GameParams.PlayerColorVariants[i])) continue;

            dropdown.options.Add(new TMP_Dropdown.OptionData(GameParams.ColorVariantNames[i], null, GameParams.PlayerColorVariants[i]));
        }
        dropdown.gameObject.SetActive(true);
        dropdown.value = 0;
        dropdown.Select();
        dropdown.RefreshShownValue();
    }
}
