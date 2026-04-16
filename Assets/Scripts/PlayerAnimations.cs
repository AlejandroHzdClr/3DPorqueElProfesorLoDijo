using System;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    private static readonly int XSpeed = Animator.StringToHash("XSpeed");
    private static readonly int YSpeed = Animator.StringToHash("YSpeed");
    private ShoulderPersonController _thirdPersonController;
    private Animator anim;
    private void Awake()
    {
        _thirdPersonController = GetComponentInParent<ShoulderPersonController>();
        anim = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _thirdPersonController.OnMoving += UpdateAnimation;
    }

    private void OnDisable()
    {
        _thirdPersonController.OnMoving -= UpdateAnimation;
    }

    private void UpdateAnimation(float xPercentage,float yPercentage)
    {
        anim.SetFloat(XSpeed,xPercentage);
        anim.SetFloat(YSpeed,yPercentage);
    }
}
