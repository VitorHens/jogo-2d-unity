using UnityEngine;

// Os estados do controlador original fazem referência a este comportamento.
public class Person : StateMachineBehaviour {
    public override void OnStateEnter(Animator animator, AnimatorStateInfo info, int layer) {
        animator.speed = 1f;
    }
}
