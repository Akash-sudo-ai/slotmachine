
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

        leverAnimator.SetTrigger("Pull");
    }

    // Animation Event: play lever sound.
    public void PlayLeverSound()
    {
        if (leverAudio != null)
            leverAudio.Play();
    }

    // Animation Event: start reels.
    public void OnLeverPulled()
    {
        slotMachine.SpinAll();
    }

    // Animation Event: animation finished.
    public void OnLeverAnimationFinished()
    {
        leverBusy = false;
    }
}
