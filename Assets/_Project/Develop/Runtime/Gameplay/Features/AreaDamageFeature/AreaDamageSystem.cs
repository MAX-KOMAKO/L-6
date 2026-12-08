using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature
{
    public class AreaDamageSystem : IInitializableSystem, IDisposableSystem
    {
        private const QueryTriggerInteraction TriggerPolicy = QueryTriggerInteraction.Ignore;
        private const string InvalidCenterMessage = "Координаты центра должны быть конечными.";
        private const string InvalidDamageMessage = "Урон должен быть конечным и неотрицательным.";
        private const string InvalidRadiusMessage = "Радиус должен быть конечным и положительным.";
        private const string EmptyMaskMessage = "Маска области должна включать хотя бы один слой.";

        private readonly CollidersRegistryService _collidersRegistryService;

        private AreaDamageMask _mask;
        private Entity _owner;

        private ReactiveVariable<float> _damage;
        private ReactiveVariable<float> _damageRadius;

        private IDisposable _requestSubscription;

        public AreaDamageSystem(CollidersRegistryService collidersRegistryService)
        {
            _collidersRegistryService = collidersRegistryService;
        }

        public void OnInit(Entity entity)
        {
            _owner = entity;
            _mask = entity.AreaDamageMaskC;
            _damage = entity.AreaDamage;
            _damageRadius = entity.AreaDamageRadius;
            _requestSubscription = entity.AreaDamageRequest.Subscribe(OnAreaDamageRequest);
        }

        public void OnDispose()
        {
            _requestSubscription.Dispose();
        }

        private void OnAreaDamageRequest(Vector3 position)
        {
            float damage = _damage.Value;
            float damageRadius = _damageRadius.Value;

            LayerMask mask = _mask.Value;

            if (float.IsFinite(position.x) == false || float.IsFinite(position.y) == false || float.IsFinite(position.z) == false)
                throw new ArgumentOutOfRangeException(nameof(position), position, InvalidCenterMessage);

            if (float.IsFinite(damage) == false || damage < 0)
                throw new ArgumentOutOfRangeException(nameof(damage), damage, InvalidDamageMessage);

            if (float.IsFinite(damageRadius) == false || damageRadius <= 0)
                throw new ArgumentOutOfRangeException(nameof(damageRadius), damageRadius, InvalidRadiusMessage);

            if (mask.value == 0)
                throw new ArgumentOutOfRangeException(nameof(mask), mask.value, EmptyMaskMessage);

            Physics.SyncTransforms();
            Collider[] colliders = Physics.OverlapSphere(position, damageRadius, mask, TriggerPolicy);
            HashSet<Entity> damagedEntities = new();

            foreach (Collider collider in colliders)
            {
                Entity target = _collidersRegistryService.GetBy(collider);

                if (target == null || target == _owner || target.HasComponent<TakeDamageRequest>() == false)
                    continue;

                if (damagedEntities.Add(target))
                    target.TakeDamageRequest.Invoke(damage);
            }
        }
    }
}
