using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class TargetTeleportDestinationSelector : ITeleportDestinationSelector
    {
        private readonly EntitiesLifeContext _lifeContext;
        private readonly ITargetSelector _targetSelector;

        public TargetTeleportDestinationSelector(EntitiesLifeContext lifeContext, ITargetSelector targetSelector)
        {
            _lifeContext = lifeContext;
            _targetSelector = targetSelector;
        }

        public bool TrySelectDestination(Vector3 position, float radius, out Vector3 destination)
        {
            Entity target = _targetSelector.SelectTargetFrom(GetTargetsWithPosition());

            if (target == null || TryGetPosition(target, out Vector3 targetPosition) == false)
            {
                destination = default;
                return false;
            }

            double horizontalOffset = (double)targetPosition.x - position.x;
            double longitudinalOffset = (double)targetPosition.z - position.z;
            double squaredDistance = horizontalOffset * horizontalOffset + longitudinalOffset * longitudinalOffset;

            if (squaredDistance <= (double)radius * radius)
            {
                destination = new Vector3(targetPosition.x, position.y, targetPosition.z);
                return true;
            }

            double scale = radius / Math.Sqrt(squaredDistance);
            destination = new Vector3(
                (float)(position.x + horizontalOffset * scale),
                position.y,
                (float)(position.z + longitudinalOffset * scale));
            return true;
        }

        private IEnumerable<Entity> GetTargetsWithPosition()
        {
            foreach (Entity candidate in _lifeContext.Entities)
            {
                if (TryGetPosition(candidate, out _))
                    yield return candidate;
            }
        }

        private static bool TryGetPosition(Entity target, out Vector3 position)
        {
            if (target.TryGetRigidbody(out Rigidbody rigidbody) && rigidbody != null)
                position = rigidbody.position;
            else if (target.TryGetTransform(out Transform transform) && transform != null)
                position = transform.position;
            else
            {
                position = default;
                return false;
            }

            return float.IsFinite(position.x) && float.IsFinite(position.y) && float.IsFinite(position.z);
        }
    }
}
