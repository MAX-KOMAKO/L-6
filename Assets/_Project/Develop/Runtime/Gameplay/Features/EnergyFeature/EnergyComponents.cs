using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.EnergyFeature
{
    public class MaxEnergy : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class CurrentEnergy : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class EnergyRegenerationInitialTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class EnergyRegenerationCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class EnergyRegenerationFraction : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class CanRegenerateEnergy : IEntityComponent
    {
        public ICompositeCondition Value;
    }
}
