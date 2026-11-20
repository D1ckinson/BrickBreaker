using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Windows
{
    public class GameOverWindow : Window
    {
        [field: SerializeField] public Button ExitButton { get; private set; }
        [field: SerializeField] public Button RestartButton { get; private set; }

        [field: SerializeField] public TMP_Text BricksSmashedText { get; private set; }
    }
}
