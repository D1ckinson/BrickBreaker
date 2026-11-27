using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Windows
{
    public class GamePauseWindow : Window
    {
        [field: SerializeField] public Button NoButton { get; private set; }
        [field: SerializeField] public Button YesButton { get; private set; }
        [field: SerializeField] public Button QuitButton { get; private set; }
        [field: SerializeField] public Button ResumeButton { get; private set; }

        [field: SerializeField] public Toggle SFXToggle { get; private set; }
        [field: SerializeField] public Toggle MusicToggle { get; private set; }

        [field: SerializeField] public Transform ConfirmQuitDialog { get; private set; }
    }
}
