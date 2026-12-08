namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public interface IGameplayDebugInput
    {
        bool IsMainMenuPressed { get; }
        bool IsAddGoldPressed { get; }
        bool IsSpendGoldPressed { get; }
        bool IsDamageHeroPressed { get; }
    }
}
