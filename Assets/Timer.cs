using UnityEngine;
using UnityEngine.SceneManagement;
public class Timer : MonoBehaviour
{
    [SerializeField] float remainingTime;

    // Update is called once per frame
    void Update()
    {
        remainingTime -= Time.deltaTime;

        if(remainingTime <= 0)
        {
            SceneManager.LoadScene("LockerRoom");
        }
    }
}
