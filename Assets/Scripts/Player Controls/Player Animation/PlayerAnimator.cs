using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

namespace TarodevController {
    public class PlayerAnimator : MonoBehaviour {
        [SerializeField] private PlayerController player;
        [SerializeField] private Animator animator;
        [SerializeField] private float animationSpeedMultiplier = 1;
        
        void FixedUpdate() {
            transform.Rotate(0f, 0f, animationSpeedMultiplier * -player._currentHorizontalSpeed);
            animator.SetFloat("currentSpeed", Math.Abs(player._currentHorizontalSpeed)/13);
            animator.SetFloat("speedMultiplier", animationSpeedMultiplier * -player._currentHorizontalSpeed);
        }
    }
}
