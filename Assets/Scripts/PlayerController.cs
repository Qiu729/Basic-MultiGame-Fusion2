using Fusion;
using Starter.ThirdPersonCharacter;
using UnityEngine;
using static Unity.Collections.Unicode;

public class PlayerController : NetworkBehaviour {
    /// <summary>
    /// 玩家控制脚本
    /// </summary>
    [SerializeField] private float speed = 5f;
    // 此函数在固定网络帧率下运行，用于处理逻辑
    public override void FixedUpdateNetwork() {
        if (GetInput(out GameplayInput input)) {
            transform.Translate(input.MoveDirection * speed * Runner.DeltaTime);
        }
    }
}
