using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Game.Scripts.Core
{
    public interface ISaveData
    {
        int MoneyCount { get; }
        int BricksSmashCount { get; }
    }
}
