using System;
using Assets.Game.Scripts.Extensions;

namespace Assets.Game.Scripts.Views
{
    public class CommonCube : Cube
    {
        protected override void OnHit()
        {
            CallHited();

            this.DestroyGameObject();
        }
    }
}
