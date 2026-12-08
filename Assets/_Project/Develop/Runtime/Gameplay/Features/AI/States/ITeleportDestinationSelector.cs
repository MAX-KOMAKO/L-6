using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal interface ITeleportDestinationSelector
    {
        bool TrySelectDestination(Vector3 position, float radius, out Vector3 destination);
    }
}
