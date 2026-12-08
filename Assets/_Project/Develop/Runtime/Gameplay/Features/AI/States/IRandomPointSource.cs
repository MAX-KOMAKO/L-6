using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal interface IRandomPointSource
    {
        Vector2 GetPointInUnitDisk();
    }
}
