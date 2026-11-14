using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Windows
{
    public class MenuWindow : Window
    {
        [field: SerializeField] public Toggle SFXToggle { get; private set; }
        [field: SerializeField] public Toggle MusicToggle { get; private set; }

        [field: SerializeField] public Button PlayButton { get; private set; }
        [field: SerializeField] public Button BackButton { get; private set; }
        [field: SerializeField] public Button SettingsButton { get; private set; }

        [field: SerializeField] public Transform MenuGroup { get; private set; }
        [field: SerializeField] public Transform RaycastBlock { get; private set; }
        [field: SerializeField] public Transform SettingsGroup { get; private set; }

        [field: SerializeField] public RectTransform Mask { get; private set; }
        [field: SerializeField] public TMP_Text BricksSmashedValueText { get; private set; }

        public Vector2 MaskDefaultSize { get; private set; }

        private void Awake()
        {
            MaskDefaultSize = Mask.sizeDelta;
        }
    }
}
