namespace EasyPeasyFirstPersonController
{
    using UnityEngine;

    public class PlayerFallState : PlayerBaseState
    {
        public PlayerFallState(FirstPersonController currentContext, PlayerStateFactory playerStateFactory)
            : base(currentContext, playerStateFactory) { }

        public override void EnterState(Animator animator)
        {
            ctx.targetFov = ctx.normalFov;
            ctx.currentBobIntensity = 0;
            ctx.targetTilt = 0;
        }

        public override void UpdateState(Animator animator)
        {
            ApplyGravity();
            HandleAirMovement();
            CheckSwitchStates(animator);
        }

        public override void ExitState() { }

        public override void CheckSwitchStates(Animator animator)
        {
            if (ctx.isGrounded && ctx.moveDirection.y <= 0)
            {
                SwitchState(factory.Grounded(), animator);
            }
            else if (ctx.CheckLedge(out _))
            {
                SwitchState(factory.LedgeGrab(), animator);
            }
            else if (ctx.isInWater)
            {
                SwitchState(factory.Swimming(), animator);
            }

        }

        private void ApplyGravity()
        {
            ctx.moveDirection.y -= ctx.gravity * Time.deltaTime;
            ctx.characterController.Move(new Vector3(0, ctx.moveDirection.y, 0) * Time.deltaTime);
        }

        private void HandleAirMovement()
        {
            Vector2 input = ctx.input.moveInput;
            Vector3 move = ctx.transform.right * input.x + ctx.transform.forward * input.y;
            ctx.characterController.Move(move * ctx.walkSpeed * 0.8f * Time.deltaTime);
        }
    }
}