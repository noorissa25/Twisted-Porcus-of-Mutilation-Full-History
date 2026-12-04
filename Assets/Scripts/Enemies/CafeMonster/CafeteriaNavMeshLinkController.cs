using UnityEngine;
using Unity.AI.Navigation;

public class CafeteriaNavMeshLinkController : MonoBehaviour
{
    public Animator doorAnimator; //cafe door animator
    public NavMeshLink navMeshLink; //connects cafe to hallway
    
    private void Update()
    {
      navMeshLink.activated = doorAnimator.GetBool("IsOpen"); //prevents the monster from going through closed door  
    }
}
