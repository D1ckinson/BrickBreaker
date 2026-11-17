using System.Collections.Generic;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Services
{
    public class LevelsGraphView : MonoBehaviour
    {
        private NodeView[] _nodes;

        public IReadOnlyList<NodeView> Nodes => _nodes;

        public LevelsGraphView SetCapacity(int count)
        {
            count.ThrowIfNegative();

            _nodes = new NodeView[count];

            return this;
        }

        public void AddNode(NodeView nodeView)
        {
            nodeView.ThrowIfNull();

            _nodes[nodeView.LevelIndex] = nodeView;
        }
    }
}
