using System;
using UnityEngine;

// 탄 한 줄의 발사 각도, 출발 위치 차이
[Serializable]
public struct ShotLane
{
    // 위쪽을 기준으로 한 발사 각도 (도)
    [SerializeField]
    private float angle;

    // 평소 출발 위치 차이 (유닛)
    [SerializeField]
    private Vector2 offset;

    // 저속 이동 중 출발 위치 차이 (유닛)
    [SerializeField]
    private Vector2 focusOffset;

    public float Angle => angle;
    public Vector2 Offset => offset;
    public Vector2 FocusOffset => focusOffset;
}
