using UnityEngine;
using Fusion;

namespace Starter.ThirdPersonCharacter {

    /// <summary>
    /// 发送给Fusion的输入数据结构。可以包含任意玩家输入数据，Fusion会在每个网络帧调用PlayerInput.OnInput()时将数据发送到服务器，并在服务器上调用PlayerController.FixedUpdateNetwork()时将数据传递给玩家控制器。
    /// </summary>
    public enum EInputButton {

    }
    public struct GameplayInput : INetworkInput {
        public Vector2 MoveDirection;
    }

    /// <summary>
    /// 处理玩家输入的脚本。它会在玩家对象上运行，并在每个网络帧收集玩家输入数据并发送给服务器。它还会处理输入积累，以确保在性能波动时输入数据的连续性。
    /// </summary>
    public sealed class PlayerInput : NetworkBehaviour {

        private GameplayInput _input;

        public override void Spawned() {
            if (HasInputAuthority == false)
                return;

            // 注册输入回调，以便在每个网络帧收集输入数据并发送给服务器。
            var networkEvents = Runner.GetComponent<NetworkEvents>();
            networkEvents.OnInput.AddListener(OnInput);
        }

        public override void Despawned(NetworkRunner runner, bool hasState) {
            if (runner == null)
                return;

            var networkEvents = runner.GetComponent<NetworkEvents>();
            if (networkEvents != null) {
                networkEvents.OnInput.RemoveListener(OnInput);
            }
        }

        private void Update() {
            // Accumulate input from Keyboard/Mouse. Input accumulation is mandatory (at least for look rotation) as Update can be
            // called multiple times before next OnInput is called - common if rendering speed is faster than Fusion simulation.

            if (HasInputAuthority == false)
                return;

            // Accumulate input only if the cursor is locked.
            if (Cursor.lockState != CursorLockMode.Locked) {
                _input.MoveDirection = default;
                return;
            }
            var moveDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            _input.MoveDirection = moveDirection.normalized;
        }

        // Fusion polls accumulated input. This callback can be executed multiple times in a row if there is a performance spike.
        private void OnInput(NetworkRunner runner, NetworkInput networkInput) {
            networkInput.Set(_input);
        }
    }
}
