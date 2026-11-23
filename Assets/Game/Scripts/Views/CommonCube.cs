using System;
using Assets.Game.Scripts.Extensions;

namespace Assets.Game.Scripts.Views
{
    public class CommonCube : Cube
    {
        public override void Hit()
        {
            CallHited();

            this.DestroyGameObject();
        }
    }
}
