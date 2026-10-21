using System.Collections;
using UnityEngine;

public class KeyPickupNotificationUI : MonoBehaviour
{
    public GameObject notificationText;
    public void ShowNotification()
    {
        StartCoroutine(DisplayNotification());
    }
    private IEnumerator DisplayNotification()
    {
        notificationText.SetActive(true);
        yield return new WaitForSeconds(3f);
        notificationText.SetActive(false);
    }
}
