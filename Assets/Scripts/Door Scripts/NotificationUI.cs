using UnityEngine;
using TMPro;
using System.Collections;

public class NotificationUI : MonoBehaviour
{
    public CanvasGroup notificationGroup; //references the notification panel
    public TextMeshProUGUI notificationText; //references its text
    public float typingSpeed = 0.04f; //controls how quickly each character appears.
    public float displayDuration = 2f; //how long the completed message is visible
    private Coroutine currentNotification;
    
    // private void Start()
    // {
    //     ShowNotification("You need the Cafeteria Key to unlock this area");
    // }
    public void ShowNotification(string message)
    {
        if (currentNotification != null) //stop the prev notification if a new one appears
        {
            StopCoroutine(currentNotification);
        }
        currentNotification = StartCoroutine(TypeNotification(message));
        
    }

    private IEnumerator TypeNotification(string message)
    {
        notificationGroup.alpha = 1f; //make the notification box visibile alpha 0 is not visible
        notificationText.text = message; //prepare to complete the message but hide its characters
        notificationText.ForceMeshUpdate();
        notificationText.maxVisibleCharacters = 0;
        int characterCount = notificationText.textInfo.characterCount; //reveal the message pne chracter at a time, like a typewriter
        for (int i = 0; i <= characterCount; i++)
        {
            notificationText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }
        yield return new WaitForSeconds(displayDuration); //keep the completed message visible briefly

        float elapsed = 0f; //fade out the notification
        float fadeDuration = 0.5f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            notificationGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }
        notificationGroup.alpha = 0f; //hide the notification completely
        currentNotification = null;
        
    }
}
