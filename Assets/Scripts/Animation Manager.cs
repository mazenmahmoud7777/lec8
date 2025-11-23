using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    public static AnimationManager Instance;
    public Animator doorAnimator;

    private void Awake()
    {
        if (doorAnimator == null)
            Debug.LogError("DoorAnimator: no Animator found.");

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void OpenDoor() => doorAnimator.SetBool("isOpen", true);
    public void CloseDoor() => doorAnimator.SetBool("isOpen", false);

    public void ToggleDoor()
    {
        bool current = doorAnimator.GetBool("isOpen");
        doorAnimator.SetBool("isOpen", !current);
    }
}
