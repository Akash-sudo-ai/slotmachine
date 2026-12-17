
using UnityEngine;

public class LeverController : MonoBehaviour
{
    [Header("References")]
    public Animator leverAnimator;
    public SlotMachineController slotMachine;
    public SpriteRenderer leverSprite;
    public AudioSource leverAudio;

    [Header("Hover Effect")]
    public Color normalColor = Color.white;
    public Color hoverColor = Color.yellow;

    private bool leverBusy;

    void Start()
    {
        if (leverSprite != null)
            leverSprite.color = normalColor;
    }

    void OnMouseEnter()
    {
        if (leverBusy) return;

        if (leverSprite != null)
            leverSprite.color = hoverColor;
    }

    void OnMouseExit()
    {
        if (leverSprite != null)
            leverSprite.color = normalColor;
    }

    void OnMouseDown()
    {
        PullLever();
    }

    public void PullLever()
    {
        if (leverBusy) return;

        leverBusy = true;

        if (leverSprite != null)
            leverSprite.color = normalColor;

        // Play lever sound immediately on click.
        if (leverAudio != null && leverAudio.clip != null)
        {
            leverAudio.PlayOneShot(leverAudio.clip);
            Debug.Log("LEVER SOUND TRIGGERED!");
        }
        else
        {
            Debug.LogError("Lever AudioSource or AudioClip is missing!");
        }

        // Play lever animation.
        if (leverAnimator != null)
        {
            leverAnimator.SetTrigger("Pull");
        }
        else
        {
            Debug.LogError("Lever Animator is missing!");
        }
    }

    // Animation Event: Start slot machine reels.
    public void OnLeverPulled()
    {
        Debug.Log("LEVER EVENT FIRED!");

        if (slotMachine != null)
        {
            slotMachine.SpinAll();
        }
        else
        {
            Debug.LogError("SlotMachine reference is missing!");
        }
    }

    // Animation Event: Unlock lever after animation.
    public void OnLeverAnimationFinished()
    {
        leverBusy = false;
    }
}
