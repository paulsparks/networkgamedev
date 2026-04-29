namespace EasyPeasyFirstPersonController
{
    using UnityEngine;

    public class PlayerGroundedState : PlayerBaseState
    {
        public PlayerGroundedState(FirstPersonController currentContext, PlayerStateFactory playerStateFactory)
            : base(currentContext, playerStateFactory) { }

        public override void EnterState(Animator animator)
        {
            ctx.moveDirection.y = -2f;
        }

        public override void UpdateState(Animator animator)
        {
            CheckSwitchStates(animator);

            ctx.targetCameraY = ctx.standingCameraHeight;

            bool isSprinting = ctx.input.sprint && ctx.input.moveInput.y > 0;
            float speed = isSprinting ? ctx.sprintSpeed : ctx.walkSpeed;

            if (ctx.input.moveInput == Vector2.zero)
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isSprinting", false);
            }
            else if (ctx.input.moveInput != Vector2.zero && !isSprinting)
            {
                animator.SetBool("isWalking", true);
                animator.SetBool("isSprinting", false);
            }
            else if (ctx.input.moveInput != Vector2.zero && isSprinting)
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isSprinting", true);
            }

            ctx.targetFov = isSprinting ? ctx.sprintFov : ctx.normalFov;
            ctx.currentBobIntensity = ctx.bobAmount * (isSprinting ? 1.5f : 1f);
            ctx.currentBobSpeed = ctx.bobSpeed * (isSprinting ? 1.3f : 1f);
            ctx.targetTilt = 0;

            ctx.targetCameraY = ctx.standingCameraHeight;

            ctx.characterController.height = Mathf.MoveTowards(
                ctx.characterController.height,
                ctx.standingCharacterControllerHeight,
                Time.deltaTime * 5f
            );

            ctx.characterController.center = Vector3.MoveTowards(
                ctx.characterController.center,
                ctx.standingCharacterControllerCenter,
                Time.deltaTime * 2.5f
            );

            Vector2 input = ctx.input.moveInput;
            Vector3 move = ctx.transform.right * input.x + ctx.transform.forward * input.y;
            Vector3 finalVelocity = move * speed;
            finalVelocity.y = -20f;
            ctx.characterController.Move(finalVelocity * Time.deltaTime);
        }

        public override void ExitState() { }

        public override void CheckSwitchStates(Animator animator)
        {
            if (ctx.input.jump && ctx.isGrounded)
            {
                SwitchState(factory.Jumping(), animator);
            }
            else if (!ctx.isGrounded)
            {
                SwitchState(factory.Fall(), animator);
            }
            else if (ctx.input.crouch && ctx.isGrounded)
            {
                SwitchState(factory.Crouching(), animator);
            }
            else if (ctx.isInWater)
            {
                SwitchState(factory.Swimming(), animator);
            }

        }
    }
}