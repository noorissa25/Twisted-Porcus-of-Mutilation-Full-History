using UnityEngine;

// YP: Puts the player's hands on the gun while aiming, using the Animator's hand IK.
// The aim animation was made for a different rifle, so without this the hands float next to the gun.
// PlayerControl works out where the gun is and where each hand goes on it (GetHandIKTargets).
//
// Unity only calls OnAnimatorIK on scripts that are on the same object as the Animator,
// so PlayerControl adds this to the character model when the game starts.
// The "Upper Body" layer in PlayerAnimator has IK Pass turned on, which is what makes Unity call OnAnimatorIK.

[RequireComponent(typeof(Animator))]
public class WeaponHandIK : MonoBehaviour
{
    private PlayerControl player;
    private Animator animator;

    public void Setup(PlayerControl owner)
    {
        player = owner;
        animator = GetComponent<Animator>();
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (player == null || animator == null)
        {
            return;
        }

        Vector3 rightPosition;
        Vector3 leftPosition;
        Quaternion rightRotation;
        Quaternion leftRotation;
        float positionWeight;
        float rotationWeight;

        bool hasTargets = player.GetHandIKTargets(out rightPosition, out rightRotation,
            out leftPosition, out leftRotation, out positionWeight, out rotationWeight);

        // YP: Not aiming, so let the animation move the hands like normal
        if (!hasTargets)
        {
            positionWeight = 0f;
            rotationWeight = 0f;
        }

        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, positionWeight);
        animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, positionWeight);
        animator.SetIKRotationWeight(AvatarIKGoal.RightHand, rotationWeight);
        animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, rotationWeight);

        if (!hasTargets)
        {
            return;
        }

        animator.SetIKPosition(AvatarIKGoal.RightHand, rightPosition);
        animator.SetIKPosition(AvatarIKGoal.LeftHand, leftPosition);
        animator.SetIKRotation(AvatarIKGoal.RightHand, rightRotation);
        animator.SetIKRotation(AvatarIKGoal.LeftHand, leftRotation);
    }
}
