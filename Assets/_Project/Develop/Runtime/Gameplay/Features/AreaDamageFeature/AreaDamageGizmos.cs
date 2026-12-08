using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature
{
    [RequireComponent(typeof(MonoEntity))]
    public class AreaDamageGizmos : MonoBehaviour
    {
#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Entity entity = GetComponent<MonoEntity>().LinkedEntity;

            if (entity == null || entity.IsInit == false || entity.IsDead.Value)
                return;

            Vector3 center = entity.Rigidbody.position;
            float radius = entity.AreaDamageRadius.Value;

            Color previousColor = Gizmos.color;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(center, radius);
            Gizmos.color = previousColor;
        }
#endif
    }
}
