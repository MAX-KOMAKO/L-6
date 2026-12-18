using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI.States;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI
{
    public class BrainsFactory
    {
        private const float HeroMouseSensitivity = 5f;

        private const float TeleportInterval = 2f;
        private const float MinimumTargetTeleportEnergyFraction = 0.4f;

        private const float GhostDirectionChangeInterval = 0.5f;
        private const float GhostMovementDuration = 2f;
        private const float GhostIdleDuration = 3f;

        private const string TeleporterNotInitialized = "Мозг Teleporter можно подключить только после инициализации сущности.";

        private readonly TimerServiceFactory _timerServiceFactory;
        private readonly AIBrainsContext _brainsContext;
        private readonly IInputService _inputService;
        private readonly EntitiesLifeContext _entitiesLifeContext;

        public BrainsFactory(DIContainer container)
        {
            _timerServiceFactory = container.Resolve<TimerServiceFactory>();
            _brainsContext = container.Resolve<AIBrainsContext>();
            _inputService = container.Resolve<IInputService>();
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
        }

        public StateMachineBrain CreateMainHeroBrain(Entity entity, Func<Vector3> getAllowedDirection)
        {
            PlayerInputMovementState movementState = new PlayerInputMovementState(entity, getAllowedDirection);
            AIStateMachine combatState = CreatePlayerCombatStateMachine(entity);

            FuncCondition hasMovement = new FuncCondition(() => getAllowedDirection() != Vector3.zero);
            FuncCondition hasNoMovement = new FuncCondition(() => hasMovement.Evaluate() == false);

            AIStateMachine stateMachine = new AIStateMachine();
            stateMachine.AddState(movementState);
            stateMachine.AddState(combatState);
            stateMachine.AddTransition(movementState, combatState, hasNoMovement);
            stateMachine.AddTransition(combatState, movementState, hasMovement);

            StateMachineBrain brain = new StateMachineBrain(stateMachine);
            _brainsContext.SetFor(entity, brain);
            return brain;
        }

        public StateMachineBrain CreateGhostBrain(Entity entity)
        {
            AIStateMachine stateMachine = CreateRandomMovementStateMachine(entity);
            StateMachineBrain brain = new StateMachineBrain(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        public IBrain CreateRandomTeleporterBrain(Entity entity)
        {
            ValidateTeleporter(entity);

            RandomTeleportDestinationSelector destinationSelector = new RandomTeleportDestinationSelector();
            AIStateMachine stateMachine = CreateTeleportStateMachine(entity, destinationSelector, entity.CanTeleport);

            return AttachTeleporterBrain(entity, stateMachine);
        }

        public IBrain CreateSmartTeleporterBrain(Entity entity)
        {
            ValidateTeleporter(entity);

            TargetTeleportDestinationSelector destinationSelector = new TargetTeleportDestinationSelector(_entitiesLifeContext, new MinHealthTargetSelector(entity));
            ICondition canTeleport = new FuncCondition(() =>
                entity.CanTeleport.Evaluate() &&
                entity.CurrentEnergy.Value >= entity.MaxEnergy.Value * MinimumTargetTeleportEnergyFraction);

            AIStateMachine stateMachine = CreateTeleportStateMachine(entity, destinationSelector, canTeleport);

            return AttachTeleporterBrain(entity, stateMachine);
        }

        private AIStateMachine CreateTeleportStateMachine(Entity entity, ITeleportDestinationSelector destinationSelector, ICondition canTeleport)
        {
            EmptyState waiting = new EmptyState();
            TeleportationState teleporting = new TeleportationState(entity, destinationSelector);

            TimerService timer = _timerServiceFactory.Create(TeleportInterval);
            List<IDisposable> disposables = new List<IDisposable>
            {
                timer,
                waiting.Entered.Subscribe(timer.Restart)
            };

            AIStateMachine stateMachine = new AIStateMachine(disposables, restartOnEnter: true);
            stateMachine.AddState(waiting);
            stateMachine.AddState(teleporting);
            stateMachine.AddTransition(waiting, teleporting, new FuncCondition(() => timer.IsOver && canTeleport.Evaluate()));
            stateMachine.AddTransition(teleporting, waiting, new FuncCondition(() => true));

            return stateMachine;
        }

        private IBrain AttachTeleporterBrain(Entity entity, AIStateMachine stateMachine)
        {
            IBrain brain = new TeleportBrain(entity, new StateMachineBrain(stateMachine));
            _brainsContext.SetFor(entity, brain);
            return brain;
        }

        private static void ValidateTeleporter(Entity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (entity.IsInit == false)
                throw new InvalidOperationException(TeleporterNotInitialized);
        }

        private AIStateMachine CreateRandomMovementStateMachine(Entity entity)
        {
            List<IDisposable> disposables = new List<IDisposable>();

            RandomMovementState randomMovementState = new RandomMovementState(entity, GhostDirectionChangeInterval);

            EmptyState emptyState = new EmptyState();

            TimerService movementTimer = _timerServiceFactory.Create(GhostMovementDuration);
            disposables.Add(movementTimer);
            disposables.Add(randomMovementState.Entered.Subscribe(movementTimer.Restart));

            TimerService idleTimer = _timerServiceFactory.Create(GhostIdleDuration);
            disposables.Add(idleTimer);
            disposables.Add(emptyState.Entered.Subscribe(idleTimer.Restart));

            FuncCondition movementTimerEndedCondition = new FuncCondition(() => movementTimer.IsOver);
            FuncCondition idleTimerEndedCondition = new FuncCondition(() => idleTimer.IsOver);

            AIStateMachine stateMachine = new AIStateMachine(disposables);

            stateMachine.AddState(randomMovementState);
            stateMachine.AddState(emptyState);

            stateMachine.AddTransition(randomMovementState, emptyState, movementTimerEndedCondition);
            stateMachine.AddTransition(emptyState, randomMovementState, idleTimerEndedCondition);

            return stateMachine;
        }

        private AIStateMachine CreatePlayerCombatStateMachine(Entity entity)
        {
            PlayerInputRotationState rotationState = new PlayerInputRotationState(entity, _inputService, HeroMouseSensitivity);
            PlayerAttackState attackState = new PlayerAttackState(entity);
            ReactiveVariable<bool> inAttackProcess = entity.InAttackProcess;

            AIStateMachine stateMachine = new AIStateMachine(restartOnEnter: true);
            stateMachine.AddState(rotationState);
            stateMachine.AddState(attackState);
            stateMachine.AddTransition(rotationState, attackState, new FuncCondition(() => _inputService.IsAttackPressed && entity.CanStartAttack.Evaluate()));
            stateMachine.AddTransition(attackState, rotationState, new FuncCondition(() => inAttackProcess.Value == false));

            return stateMachine;
        }
    }
}