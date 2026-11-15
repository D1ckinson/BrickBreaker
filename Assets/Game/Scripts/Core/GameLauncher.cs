using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.GameStates;
using Assets.Game.Scripts.Tools;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace Assets.Game.Scripts.Core
{
    [Preserve]
    public class GameLauncher : IStartable
    {
        private readonly StateMachine _stateMachine;
        private readonly SettingApplier _settingApplier;
        private readonly SaveInitializer _saveInitializer;

        private readonly MenuState _menuState;
        private readonly LevelSelectionState _levelSelectionState;

        public GameLauncher(
            StateMachine stateMachine,
            SettingApplier settingApplier,
            SaveInitializer saveInitializer,
            MenuState menuState,
            LevelSelectionState levelSelectionState)
        {
            _stateMachine = stateMachine.ThrowIfNull();
            _settingApplier = settingApplier.ThrowIfNull();
            _saveInitializer = saveInitializer.ThrowIfNull();

            _menuState = menuState.ThrowIfNull();
            _levelSelectionState = levelSelectionState.ThrowIfNull();
        }

        public void Start()
        {
            _settingApplier.ApplyAll();
            _saveInitializer.Initialize();

            _stateMachine
                .Add(_menuState)
                .Add(_levelSelectionState)
                .SetState<MenuState>();
        }
    }
}