using UnityEngine;

public class FinalBossDoorController : MonoBehaviour
{
    [Header("Auditorium Door")]
    [SerializeField] private AutomaticDoor auditoriumDoor;

    [Header("Three Required Locks")]
    [SerializeField] private DoorLockSystem lock1;
    [SerializeField] private DoorLockSystem lock2;
    [SerializeField] private DoorLockSystem lock3;

    private void Start()
    {
        auditoriumDoor.isLocked = true;
    }
    private void Update()
    {
        if (lock1.IsUnlocked && lock2.IsUnlocked && lock3.IsUnlocked)
        {
            auditoriumDoor.isLocked = false;
        }
    }
}
