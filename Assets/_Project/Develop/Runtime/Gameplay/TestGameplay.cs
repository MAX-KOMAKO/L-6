using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay
{
    public class TestGameplay : MonoBehaviour
    {
        private const float DebugHeroDamage = 50f;
        private const float RandomTeleporterSpawnDistance = 9f;
        private const float NearTargetSpawnDistance = 3f;
        private const float FarTargetSpawnDistance = 9f;
        private const float FarTargetHealth = 75f;

        [SerializeField] private DemoScenario _scenario;

        private IGameplayDebugInput _debugInput;
        private EntitiesFactory _entitiesFactory;
        private BrainsFactory _brainsFactory;

        private Entity _hero;
        private bool _isRunning;

        public void Initialize(DIContainer container)
        {
            _debugInput = container.Resolve<IGameplayDebugInput>();
            _entitiesFactory = container.Resolve<EntitiesFactory>();
            _brainsFactory = container.Resolve<BrainsFactory>();
        }

        public void Run()
        {
            switch (_scenario)
            {
                case DemoScenario.HeroAndRandomTeleporters:
                    SpawnHeroAndRandomTeleporters();
                    break;

                case DemoScenario.SmartTeleporter:
                    SpawnSmartTeleporterAndTargets();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_scenario), _scenario, null);
            }

            _isRunning = true;
        }

        public void Stop()
        {
            _isRunning = false;
            _hero = null;
        }

        private void Update()
        {
            if (_isRunning == false)
                return;

            if (_hero != null && _hero.IsInit && _debugInput.IsDamageHeroPressed)
                _hero.TakeDamageRequest.Invoke(DebugHeroDamage);
        }

        private void SpawnHeroAndRandomTeleporters()
        {
            _hero = _entitiesFactory.CreateHero(Vector3.zero, out Func<Vector3> getAllowedDirection);
            _brainsFactory.CreateMainHeroBrain(_hero, getAllowedDirection);

            SpawnRandomTeleporter(Vector3.forward * RandomTeleporterSpawnDistance);
            SpawnRandomTeleporter(Vector3.left * RandomTeleporterSpawnDistance);
        }

        private void SpawnRandomTeleporter(Vector3 position)
        {
            Entity teleporter = _entitiesFactory.CreateTeleporter(position);
            _brainsFactory.CreateRandomTeleporterBrain(teleporter);
        }

        private void SpawnSmartTeleporterAndTargets()
        {
            _entitiesFactory.CreateGhost(Vector3.left * NearTargetSpawnDistance);

            Entity farTarget = _entitiesFactory.CreateGhost(Vector3.right * FarTargetSpawnDistance);
            farTarget.CurrentHealth.Value = FarTargetHealth;

            Entity teleporter = _entitiesFactory.CreateTeleporter(Vector3.zero);
            _brainsFactory.CreateSmartTeleporterBrain(teleporter);
        }

        private enum DemoScenario
        {
            HeroAndRandomTeleporters,
            SmartTeleporter
        }
    }
}
