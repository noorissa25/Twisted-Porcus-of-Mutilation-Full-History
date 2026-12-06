using UnityEngine;
using System.Collections;

public class BathtubSink : MonoBehaviour
{
    [Header("Ojects")]
    public Transform bathtubBody; //the body will sink into the tub
    public Transform bathtubBlood; //the blood will rise
    [Header("Animation Settings")]
    public float sinkDistance = 0.5f; //how far they bosy sinks
    public float bloodHeightIncrease = 0.05f; //how high up the blood rises
    public float animationDuration = 4f; //how many seconds the animation will take
    private bool hasStarted = false; //prevents the animation from playing more than once

    public void StartSinking() //called when the player press E to collect the bedroom key
    {
        if (!hasStarted) //only start if the animation isnt already playing
        {
            hasStarted = true;
            GetComponent<AudioSource>().Play();
            StartCoroutine(SinkAnimation()); //begin the sinking animation
        }
    }
    private IEnumerator SinkAnimation() //move the body downward and the blood up
    {
        Vector3 bodyStart = bathtubBody.position; //save the orginal pos of the body and blood
        Vector3 bloodStartScale = bathtubBlood.localScale;
        Vector3 bloodStartPosition = bathtubBlood.position;
        Vector3 bodyEnd = bodyStart + Vector3.down * sinkDistance; //calc where the body and bloos show be
        Vector3 bloodEndScale = bloodStartScale + new Vector3(0f, bloodHeightIncrease, 0f);
        float heightChange = bloodHeightIncrease * bathtubBlood.lossyScale.y / bathtubBlood.localScale.y;
        Vector3 bloodEndPosition = bloodStartPosition + Vector3.up * (heightChange / 2f);
        float elapsed = 0f; //tracks how much time passed
        while (elapsed < animationDuration) //continue animating until the duration is reached
        {
            elapsed += Time.deltaTime; //add the time since the prev frame
            float t = Mathf.Clamp01(elapsed / animationDuration); //calc the animation progress from 0 to 1
            t = Mathf.SmoothStep(0f, 1f, t); //make the movement start and stop smootly
            bathtubBody.position = Vector3.Lerp(bodyStart, bodyEnd, t); //same time they move
            bathtubBlood.localScale = Vector3.Lerp(bloodStartScale, bloodEndScale, t);
            bathtubBlood.position = Vector3.Lerp(bloodStartPosition, bloodEndPosition, t);           
            yield return null;
        }
        bathtubBody.position = bodyEnd; //both objects reach theri final pos
        bathtubBlood.localScale = bloodEndScale;
        bathtubBlood.position = bloodEndPosition;
        bathtubBody.gameObject.SetActive(false); //hide the body because it looks funny on the kitchen ceiling
    }
}
