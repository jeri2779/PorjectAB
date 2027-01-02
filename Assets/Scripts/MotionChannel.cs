using System;
using UnityEngine;

// 적 경로 연결의 등록, 해제 알림 전달
[CreateAssetMenu(menuName = "Enemies/Motion Channel")]
public class MotionChannel : ScriptableObject
{
    // 적 경로 등록 알림 (이동 시스템이 없는 씬에서도 호출되므로 빈 처리로 시작)
    public event Action<EnemyPathLink> LinkAdded = delegate { };

    // 적 경로 해제 알림 (이동 시스템이 없는 씬에서도 호출되므로 빈 처리로 시작)
    public event Action<EnemyPathLink> LinkRemoved = delegate { };

    // 경로 연결 등록 알림 발행
    public void AddLink(EnemyPathLink pathLink)
    {
        LinkAdded(pathLink);
    }

    // 경로 연결 해제 알림 발행
    public void RemoveLink(EnemyPathLink pathLink)
    {
        LinkRemoved(pathLink);
    }
}
