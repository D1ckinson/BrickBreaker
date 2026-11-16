using Unity.Cinemachine;

namespace Assets.Game.Scripts.Extensions
{
    public static class CinemachineCameraExtension
    {
        public static void SetFOV(this CinemachineCamera camera, float fov)
        {
            LensSettings lens = camera.Lens;
            lens.FieldOfView = fov;
            camera.Lens = lens;
        }
    }
}
