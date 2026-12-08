using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class DesktopInput : IInputService, IGameplayDebugInput
    {
        private const string HorizontalAxisName = "Horizontal";
        private const string VerticalAxisName = "Vertical";
        private const string MouseHorizontalAxisName = "Mouse X";

        private const KeyCode AttackButton = KeyCode.Mouse0;
        private const KeyCode MainMenuKey = KeyCode.F;
        private const KeyCode AddGoldKey = KeyCode.Alpha1;
        private const KeyCode SpendGoldKey = KeyCode.Alpha2;
        private const KeyCode DamageHeroKey = KeyCode.Space;

        public bool IsEnabled { get; set; } = true;
        public float MouseHorizontalDelta => IsEnabled ? Input.GetAxisRaw(MouseHorizontalAxisName) : 0f;
        public bool IsAttackPressed => IsEnabled && Input.GetKeyDown(AttackButton);

        public bool IsMainMenuPressed => IsEnabled && Input.GetKeyDown(MainMenuKey);
        public bool IsAddGoldPressed => IsEnabled && Input.GetKeyDown(AddGoldKey);
        public bool IsSpendGoldPressed => IsEnabled && Input.GetKeyDown(SpendGoldKey);
        public bool IsDamageHeroPressed => IsEnabled && Input.GetKeyDown(DamageHeroKey);

        public Vector3 Direction
        {
            get
            {
                if (IsEnabled == false)
                    return Vector3.zero;

                return new Vector3(Input.GetAxisRaw(HorizontalAxisName), 0, Input.GetAxisRaw(VerticalAxisName));
            }
        }
    }
}
