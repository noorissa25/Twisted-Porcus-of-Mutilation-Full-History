using UnityEngine;
using MagiciansForHire.Items;
using UnityEngine.InputSystem;
using System.Collections;

public class CafeteriaLock : MonoBehaviour
{
    public AutomaticDoor cafeteriaDoor;
    public GameObject lockVisuals;

    private bool isUnlocked = false;
    private bool playerNearby = false;

    private void Update()
    {
        if (playerNearby && !isUnlocked && Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            if (KeyPickup.HasKey("CafeteriaKey"))
            {
                UnlockDoor();
            }
            else 
            {
                Debug.Log("You need the Cafeteria Key.");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    private void UnlockDoor()
    {
        isUnlocked = true;
        cafeteriaDoor.isLocked = false;

        //cafeteriaDoor.doorAnimator.SetBool("IsOpen", true);

        StartCoroutine(HideLockVisuals());

        Debug.Log("Cafeteria unlocked!");
    }

    private IEnumerator HideLockVisuals()
    {
        Vector3 originalScale = lockVisuals.transform.localScale;
        float duration = 3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
        
        float progress = Mathf.Clamp01(elapsed/duration);
        lockVisuals.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, progress);
        yield return null;
        }
        lockVisuals.SetActive(false);
        cafeteriaDoor.doorAnimator.SetBool("IsOpen", true);
    }
    

}
