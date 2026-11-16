using System.Collections.Generic;
using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // Keeps the long neck pig's curved neck while it plays borrowed animations.
    //
    // The long neck pig has no animations of its own (only a timid idle), so it uses the
    // zombie and player clips through Unity's Humanoid rig. A humanoid only has one short
    // neck bone, so those clips pull all of the pig's neck bones straight up and the head
    // ends up in the ceiling.
    //
    // This script remembers how the neck and head bones are posed in the original model,
    // then puts them back every frame AFTER the Animator has moved the rest of the body.
    // The body, arms and legs still animate normally, only the neck keeps its own shape.

    public class LongNeckPoseFix : MonoBehaviour
    {
        [Tooltip("The neck and head bones to keep in their original pose. Leave empty to find them automatically (any child bone with \"Neck\" or \"Head\" in its name).")]
        [SerializeField] private Transform[] neckBones;

        [Tooltip("How much of the original neck pose to keep. 1 = fully the original curve, 0 = fully the animation.")]
        [SerializeField, Range(0f, 1f)] private float keepOriginalPose = 1f;

        // The original local rotation of each neck bone, saved before any animation runs
        private Quaternion[] originalRotations;

        private void Awake()
        {
            // If no bones were set in the Inspector, look for them by name
            if (neckBones == null || neckBones.Length == 0)
            {
                neckBones = FindNeckBones();
            }

            // Save the starting pose. Awake runs before the Animator's first update,
            // so these are still the rotations from the original model.
            originalRotations = new Quaternion[neckBones.Length];
            for (int i = 0; i < neckBones.Length; i++)
            {
                originalRotations[i] = neckBones[i].localRotation;
            }
        }

        // LateUpdate runs after the Animator has posed the body this frame,
        // so whatever we set here is what ends up on screen.
        private void LateUpdate()
        {
            for (int i = 0; i < neckBones.Length; i++)
            {
                if (neckBones[i] == null)
                {
                    continue;
                }

                neckBones[i].localRotation = Quaternion.Slerp(neckBones[i].localRotation, originalRotations[i], keepOriginalPose);
            }
        }

        // Finds every child bone with "Neck" or "Head" in its name, skipping the "Nub" end
        // markers that 3ds Max adds (they're not real bones and never move).
        private Transform[] FindNeckBones()
        {
            List<Transform> found = new List<Transform>();

            foreach (Transform bone in GetComponentsInChildren<Transform>())
            {
                string boneName = bone.name;
                bool isNeckOrHead = boneName.Contains("Neck") || boneName.Contains("Head");

                if (isNeckOrHead && !boneName.Contains("Nub"))
                {
                    found.Add(bone);
                }
            }

            if (found.Count == 0)
            {
                Debug.LogWarning($"{name}: LongNeckPoseFix couldn't find any neck or head bones. Drag them into the Neck Bones list.", this);
            }

            return found.ToArray();
        }
    }
}
