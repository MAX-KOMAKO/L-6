using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature
{
    public class RigidbodyRotationSystem : IInitializableSystem, IUpdatableSystem
    {
        private Rigidbody _rigidbody;

        private ReactiveVariable<float> _rotationSpeed;
        private ReactiveVariable<Vector3> _direction;

        private ICompositeCondition _canRotate;
        private RotationDelta _rotationDelta;
        private Quaternion _requestedRotation;

        public void OnInit(Entity entity)
        {
            _rigidbody = entity.Rigidbody;
            _rotationSpeed = entity.RotationSpeed;
            _direction = entity.RotationDirection;

            _canRotate = entity.CanRotate;

            if (_direction.Value != Vector3.zero)
                _rigidbody.transform.rotation = Quaternion.LookRotation(_direction.Value.normalized);

            if (entity.TryGetComponent(out _rotationDelta))
                _requestedRotation = _rigidbody.transform.rotation;
        }

        public void OnUpdate(float deltaTime)
        {
            float rotationDelta = ConsumeRotationDelta();

            if (_canRotate.Evaluate() == false)
                return;

            if (_rotationDelta == null)
            {
                if (_direction.Value != Vector3.zero)
                    _rigidbody.MoveRotation(RotateTowardsDirection(_rigidbody.rotation, deltaTime));

                return;
            }

            if (_direction.Value != Vector3.zero)
                _requestedRotation = RotateTowardsDirection(_requestedRotation, deltaTime);
            else if (rotationDelta != 0f)
                _requestedRotation = Quaternion.AngleAxis(rotationDelta, Vector3.up) * _requestedRotation;

            _rigidbody.MoveRotation(_requestedRotation);
        }

        private float ConsumeRotationDelta()
        {
            if (_rotationDelta == null)
                return 0f;

            float rotationDelta = _rotationDelta.Value;
            _rotationDelta.Value = 0f;
            return rotationDelta;
        }

        private Quaternion RotateTowardsDirection(Quaternion rotation, float deltaTime)
        {
            Quaternion lookRotation = Quaternion.LookRotation(_direction.Value.normalized);
            float step = _rotationSpeed.Value * deltaTime;

            return Quaternion.RotateTowards(rotation, lookRotation, step);
        }
    }
}
