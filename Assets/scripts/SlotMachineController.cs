
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class SlotMachineController : MonoBehaviour
{
    [Header("Reel References")]
    public ReelScroller[] reels;

    [Header("Result UI")]
    public TMP_Text jackpotText;
    public TMP_Text badLuckText;
    public GameObject retryButton;

    [Header("Reel Audio")]
    public AudioSource reelSpinAudio;

    [Header("Result Sounds")]
    public AudioSource resultAudio;
    public AudioClip jackpotSound;
    public AudioClip badLuckSound;

    private bool machineRunning;

    void Start()
    {
        HideResults();

        if (reelSpinAudio != null)
        {
            reelSpinAudio.loop = true;
            reelSpinAudio.playOnAwake = false;
        }

        if (resultAudio != null)
            resultAudio.playOnAwake = false;
    }

    void HideResults()
    {
        if (jackpotText != null)
            jackpotText.gameObject.SetActive(false);

        if (badLuckText != null)
            badLuckText.gameObject.SetActive(false);

        if (retryButton != null)
            retryButton.SetActive(false);
    }

    public void SpinAll()
    {
        if (machineRunning)
            return;

        if (reels == null || reels.Length != 3)
        {
            Debug.LogError("Assign exactly 3 reels!");
            return;
        }

        HideResults();
        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        machineRunning = true;

        Debug.Log("SLOT MACHINE STARTED!");

        // Start reel spinning sound.
        if (reelSpinAudio != null)
        {
            reelSpinAudio.loop = true;
            reelSpinAudio.Play();
        }

        // Start all reels.
        foreach (ReelScroller reel in reels)
        {
            if (reel == null)
            {
                Debug.LogError("A reel reference is missing!");

                if (reelSpinAudio != null)
                    reelSpinAudio.Stop();

                machineRunning = false;
                yield break;
            }

            reel.StartSpin();
        }

        // Wait until all reels stop.
        while (true)
        {
            bool anySpinning = false;

            foreach (ReelScroller reel in reels)
            {
                if (reel.IsSpinning)
                {
                    anySpinning = true;
                    break;
                }
            }

            if (!anySpinning)
                break;

            yield return null;
        }

        // Stop reel spinning sound.
        if (reelSpinAudio != null)
            reelSpinAudio.Stop();

        // Get actual selected sprites.
        Sprite result1 = reels[0].ResultSprite;
        Sprite result2 = reels[1].ResultSprite;
        Sprite result3 = reels[2].ResultSprite;

        Debug.Log(
            "RESULTS: " +
            (result1 != null ? result1.name : "NULL") + ", " +
            (result2 != null ? result2.name : "NULL") + ", " +
            (result3 != null ? result3.name : "NULL")
        );

        // Compare actual sprite references.
        if (result1 != null &&
            result1 == result2 &&
            result2 == result3)
        {
            Debug.Log("JACKPOT!");

            if (jackpotText != null)
                jackpotText.gameObject.SetActive(true);

            if (resultAudio != null && jackpotSound != null)
                resultAudio.PlayOneShot(jackpotSound);
        }
        else
        {
            Debug.Log("BAD LUCK!");

            if (badLuckText != null)
                badLuckText.gameObject.SetActive(true);

            if (resultAudio != null && badLuckSound != null)
                resultAudio.PlayOneShot(badLuckSound);
        }

        // Show retry button.
        if (retryButton != null)
            retryButton.SetActive(true);

        machineRunning = false;
    }

    // Retry button function.
    public void Retry()
    {
        if (reelSpinAudio != null)
            reelSpinAudio.Stop();

        if (resultAudio != null)
            resultAudio.Stop();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
