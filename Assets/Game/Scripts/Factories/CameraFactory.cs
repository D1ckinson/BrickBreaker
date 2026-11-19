using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Factories
{
    [Preserve]
    public class CameraFactory
    {
        private readonly CameraFactorySettings _settings;

        public CameraFactory(GameConfig gameConfig)
        {
            gameConfig.ThrowIfNull();

            _settings = gameConfig.CameraFactorySettings;
        }

        public CinemachineCamera CreateCamera()
        {
            CinemachineCamera camera = _settings.CameraPrefab.Instantiate();
            camera.SetFOV(_settings.FOV);

            return camera;
        }

        public CinemachineCamera CreateGameCamera()
        {
            CinemachineCamera camera = _settings.CameraPrefab.Instantiate();

            camera.transform.rotation = Quaternion.Euler(_settings.GameCameraRotation);
            camera.SetFOV(_settings.FOV);

            return camera;
        }
    }
}
