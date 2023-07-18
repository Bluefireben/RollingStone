using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

namespace TarodevController {
    public class PlayerAnimator : MonoBehaviour {
        [SerializeField] private PlayerController player;
        [SerializeField] private Animator animator;
        
        void FixedUpdate() {
            //transform.Rotate(0f, 0f, animationSpeedMultiplier * -player._currentHorizontalSpeed);
            animator.SetFloat("speedMultiplier", -(player._currentHorizontalSpeed/13));
        }
    }
}
