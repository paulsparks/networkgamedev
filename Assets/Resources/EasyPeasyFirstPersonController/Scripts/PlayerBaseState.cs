using UnityEngine;

namespace EasyPeasyFirstPersonController
{
    public abstract class PlayerBaseState
    {
        protected FirstPersonController ctx;
        protected PlayerStateFactory factory;

        public PlayerBaseState(FirstPersonController currentContext, PlayerStateFactory playerStateFactory)
        {
            ctx = currentContext;
            factory = playerStateFactory;
        }

        public abstract void EnterState(Animator animator);
        public abstract void UpdateState(Animator animator);
        public abstract void ExitState();
        public abstract void CheckSwitchStates(Animator animator);

        protected void SwitchState(PlayerBaseState newState, Animator animator)
        {
            ExitState();
            newState.EnterState(animator);
            ctx.CurrentState = newState;
        }
    }
}