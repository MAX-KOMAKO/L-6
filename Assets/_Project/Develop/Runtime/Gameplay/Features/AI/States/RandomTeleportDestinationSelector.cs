using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class RandomTeleportDestinationSelector : ITeleportDestinationSelector
    {
        private const double ZeroDisplacementTolerance = 0.0001;

        private readonly IRandomPointSource _pointSource;

        public RandomTeleportDestinationSelector(IRandomPointSource pointSource)
        {
            _pointSource = pointSource;
        }

        public bool TrySelectDestination(Vector3 position, float radius, out Vector3 destination)
        {
            Vector2 offset = _pointSource.GetPointInUnitDisk() * radius;
            destination = new Vector3(position.x + offset.x, position.y, position.z + offset.y);

            double horizontalOffset = (double)destination.x - position.x;
            double longitudinalOffset = (double)destination.z - position.z;
            double squaredDistance = horizontalOffset * horizontalOffset + longitudinalOffset * longitudinalOffset;

            if (squaredDistance <= ZeroDisplacementTolerance * ZeroDisplacementTolerance)
            {
                destination = default;
                return false;
            }

            return true;
        }
    }
}
