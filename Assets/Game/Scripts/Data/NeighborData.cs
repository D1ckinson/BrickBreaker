using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Data
{
    public readonly struct NeighborData
    {
        public readonly NodeView NodeView;
        public readonly LineRenderer Line;

        public NeighborData(NodeView nodeView, LineRenderer line)
        {
            NodeView = nodeView.ThrowIfNull();
            Line = line.ThrowIfNull();
        }
    }
}
