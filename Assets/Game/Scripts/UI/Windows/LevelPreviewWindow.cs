using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Windows
{
    public class LevelPreviewWindow : Window
    {
        [field: SerializeField] public Button CloseButton { get; private set; }
        [field: SerializeField] public Button StartButton { get; private set; }
        [field: SerializeField] public TMP_Text LevelNameText { get; private set; }
    }
}
