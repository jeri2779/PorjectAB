using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

// 임시 숫자키 입력 전용
public partial class ShotLoop
{
    [SerializeField]
    private ShotData testPrimary;

    [SerializeField]
    private ShotData testSecondary;

    [SerializeField]
    private ShotData testThird;

    [SerializeField]
    private ShotData testFourth;

    [SerializeField]
    private SubShotData testSubFirst;

    [SerializeField]
    private SubShotData testSubSecond;

    // 시작 전에 연결한 무기 중 가장 큰 풀 크기, 옵션 수 확보
    partial void ReserveSlots(ref int mainCapacity, ref int subCapacity, ref int optionCount)
    {
        mainCapacity = GetCapacity(mainCapacity, testPrimary);
        mainCapacity = GetCapacity(mainCapacity, testSecondary);
        mainCapacity = GetCapacity(mainCapacity, testThird);
        mainCapacity = GetCapacity(mainCapacity, testFourth);
        subCapacity = GetCapacity(subCapacity, testSubFirst);
        subCapacity = GetCapacity(subCapacity, testSubSecond);
        optionCount = GetLaneCount(optionCount, testSubFirst);
        optionCount = GetLaneCount(optionCount, testSubSecond);
    }

    // 할당된 무기의 최대 탄 수 비교
    private int GetCapacity(int capacity, ShotPattern weapon)
    {
        if (weapon == null)
        {
            return capacity;
        }

        return Mathf.Max(capacity, weapon.Capacity);
    }

    // 할당된 서브샷의 옵션 수 비교
    private int GetLaneCount(int count, SubShotData weapon)
    {
        if (weapon == null)
        {
            return count;
        }

        return Mathf.Max(count, weapon.LaneCount);
    }

    // PlayerInput의 숫자키 1~4 입력 전달
    public void OnWeapon(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        InputControl button = context.control;
        ShotData weapon = GetWeapon(button);
        SwitchWeapon(pressed, weapon);
    }

    // 키에 연결된 테스트 메인샷 조회
    private ShotData GetWeapon(InputControl button)
    {
        switch (button)
        {
            case KeyControl { keyCode: Key.Digit1 }:
                return testPrimary;
            case KeyControl { keyCode: Key.Digit2 }:
                return testSecondary;
            case KeyControl { keyCode: Key.Digit3 }:
                return testThird;
            case KeyControl { keyCode: Key.Digit4 }:
                return testFourth;
            default:
                return null;
        }
    }

    // 키를 누른 순간 메인샷이 연결되어 있으면 전환
    private void SwitchWeapon(bool pressed, ShotData weapon)
    {
        if (weapon == null)
        {
            return;
        }

        if (pressed)
        {
            EquipWeapon(weapon);
        }
    }

    // PlayerInput의 숫자키 5, 6 입력 전달
    public void OnSubWeapon(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        InputControl button = context.control;
        SubShotData weapon = GetSubWeapon(button);
        SwitchSub(pressed, weapon);
    }

    // 키에 연결된 테스트 서브샷 조회
    private SubShotData GetSubWeapon(InputControl button)
    {
        switch (button)
        {
            case KeyControl { keyCode: Key.Digit5 }:
                return testSubFirst;
            case KeyControl { keyCode: Key.Digit6 }:
                return testSubSecond;
            default:
                return null;
        }
    }

    // 키를 누른 순간 서브샷이 연결되어 있으면 전환
    private void SwitchSub(bool pressed, SubShotData weapon)
    {
        if (weapon == null)
        {
            return;
        }

        if (pressed)
        {
            EquipSub(weapon);
        }
    }
}
