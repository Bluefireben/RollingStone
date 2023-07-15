using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TarodevController {
    public class PlayerAnimator : MonoBehaviour {
        [SerializeField] private PlayerController player;
        [SerializeField] private float animationSpeed = 1;
        
        void FixedUpdate() {
            transform.Rotate(0f, 0f, animationSpeed * -player._currentHorizontalSpeed);
        }
    }
}
