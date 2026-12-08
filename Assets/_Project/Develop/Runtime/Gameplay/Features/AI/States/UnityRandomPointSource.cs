using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class UnityRandomPointSource : IRandomPointSource
    {
        public Vector2 GetPointInUnitDisk() => Random.insideUnitCircle;
    }
}
