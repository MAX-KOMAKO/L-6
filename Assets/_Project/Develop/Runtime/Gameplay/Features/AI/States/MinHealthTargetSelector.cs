using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class MinHealthTargetSelector : ITargetSelector
    {
        private readonly Entity _source;

        public MinHealthTargetSelector(Entity source)
        {
            _source = source;
        }

        public Entity SelectTargetFrom(IEnumerable<Entity> targets)
        {
            Entity weakestTarget = null;
            float lowestHealth = float.PositiveInfinity;

            foreach (Entity target in targets)
            {
                if (target == null || target == _source || target.IsInit == false)
                    continue;

                if (target.TryGetIsDead(out ReactiveVariable<bool> isDead) && (isDead == null || isDead.Value))
                    continue;

                if (target.TryGetCurrentHealth(out ReactiveVariable<float> health) == false || health == null)
                    continue;

                float currentHealth = health.Value;

                if (float.IsFinite(currentHealth) == false || currentHealth <= 0 || currentHealth >= lowestHealth)
                    continue;

                if (target.TryGetTakeDamageRequest(out ReactiveEvent<float> damageRequest) == false || damageRequest == null)
                    continue;

                if (target.TryGetCanApplyDamage(out ICompositeCondition canApplyDamage) &&
                    (canApplyDamage == null || canApplyDamage.Evaluate() == false))
                    continue;

                weakestTarget = target;
                lowestHealth = currentHealth;
            }

            return weakestTarget;
        }
    }
}
