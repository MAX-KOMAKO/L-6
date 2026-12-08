using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.TeleportFeature
{
    public class TeleportDamageTriggerSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveEvent<Vector3> _areaDamageRequest;
        private IDisposable _teleportSubscription;

        public void OnInit(Entity entity)
        {
            _areaDamageRequest = entity.AreaDamageRequest;
            _teleportSubscription = entity.TeleportEvent.Subscribe(OnTeleport);
        }

        public void OnDispose()
        {
            _teleportSubscription.Dispose();
        }

        private void OnTeleport(Vector3 position) => _areaDamageRequest.Invoke(position);
    }
}
