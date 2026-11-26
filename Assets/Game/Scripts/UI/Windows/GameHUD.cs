using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Windows
{
    public class GameHUD : Window
    {
        [field: SerializeField] public Button PauseButton { get; private set; }
        [field: SerializeField] public Transform PowerupsGroup { get; private set; }
        [field: SerializeField] public TMP_Text BricksSmashedCountText { get; private set; }
    }
}
