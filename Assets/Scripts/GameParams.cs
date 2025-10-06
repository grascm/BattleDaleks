using System.Collections.Generic;

using UnityEngine;
using UnityEngine.InputSystem;

class GameParams
{
    public static readonly int MaxPlayersCount = 6;

    public static readonly Color[] PlayerColorVariants = new Color[6] {
        new Color(1.0f, 0.0f, 0.0f, 1.0f),
        new Color(0.0f, 1.0f, 0.0f, 1.0f),
        new Color(0.0f, 0.0f, 1.0f, 1.0f),
        new Color(1.0f, 0.65f, 0.0f, 1.0f),
        new Color(1.0f, 1.0f, 0.0f, 1.0f),
        new Color(1.0f, 1.0f, 1.0f, 1.0f)
    };

    public static readonly string[] ColorVariantNames = new string[6] {
        "Красный",
        "Зеленый",
        "Синий",
        "Оранжевый",
        "Желтый",
        "Белый"
    };

    public static readonly string ColorPrompt = "Выберите цвет контроллера";

    public static int PlayersCount = MaxPlayersCount;
    public static int LastWinner = -1;
    public static List<InputDevice> PlayerInputs = new List<InputDevice>();
    public static List<Color> PlayerColors = new List<Color>();
    public static List<string> PlayerColorNames = new List<string>();
};