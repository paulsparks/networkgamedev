namespace EasyPeasyFirstPersonController
{
    using UnityEngine;

    public class PlayerJumpingState : PlayerBaseState
    {
        public PlayerJumpingState(FirstPersonController currentContext, PlayerStateFactory playerStateFactory)
            : base(currentContext, playerStateFactory) { }

        public override void EnterState(Animator animator)
        {
            animator.SetTrigger("jump");
            animator.SetBool("isMidAir", true);
            HandleJump();
        }

        public override void UpdateState(Animator animator)
        {
            ctx.targetFov = ctx.normalFov;
            ctx.currentBobIntensity = 0;
            ctx.targetTilt = 0;

            CheckSwitchStates(animator);
            ApplyGravity();
            HandleAirMovement();
        }
        public override void ExitState() { }

        public override void CheckSwitchStates(Animator animator)
        {
            if (ctx.isGrounded && ctx.moveDirection.y < 0)
            {
                SwitchState(factory.Grounded(), animator);
                animator.SetBool("isMidAir", false);
            }
            else if (ctx.CheckLedge(out _))
            {
                SwitchState(factory.LedgeGrab(), animator);
                animator.SetBool("isMidAir", false);
            }
            else if (ctx.isInWater)
            {
                SwitchState(factory.Swimming(), animator);
                animator.SetBool("isMidAir", false);
            }
        }

        private void HandleJump()
        {
            ctx.moveDirection.y = ctx.jumpSpeed;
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
            if (ctx.input.sprint)
            {
                ctx.characterController.Move(move * ctx.sprintSpeed * Time.deltaTime);
            }
            else
            {
                ctx.characterController.Move(move * ctx.walkSpeed * Time.deltaTime);
            }
        }
    }
}