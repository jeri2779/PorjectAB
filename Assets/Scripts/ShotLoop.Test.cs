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

    // 시작 전에 연결한 무기 중 가장 큰 풀 크기 확보
    partial void ReserveSlots(ref int capacity)
    {
        capacity = GetCapacity(capacity, testPrimary);
        capacity = GetCapacity(capacity, testSecondary);
        capacity = GetCapacity(capacity, testThird);
        capacity = GetCapacity(capacity, testFourth);
    }

    // 할당된 무기의 최대 탄 수 비교
    private int GetCapacity(int capacity, ShotData weapon)
    {
        if (weapon == null)
        {
            return capacity;
        }

        return Mathf.Max(capacity, weapon.Capacity);
    }

    // PlayerInput의 숫자키 입력 전달
    public void OnWeapon(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        InputControl button = context.control;
        ShotData weapon = GetWeapon(button);
        SwitchWeapon(pressed, weapon);
    }

    // 키에 연결된 테스트 무기 조회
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

    // 키를 누른 순간 무기가 연결되어 있으면 전환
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
}
