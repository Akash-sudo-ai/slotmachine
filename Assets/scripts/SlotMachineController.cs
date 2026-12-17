
using UnityEngine;
using System.Collections;

public class SlotMachineController : MonoBehaviour
{
    [Header("Reel References")]
    public ReelScroller[] reels;

    private bool machineRunning;

    public void SpinAll()
    {
        if (machineRunning) return;

        if (reels == null || reels.Length != 3)
        {
            Debug.LogError("Assign exactly 3 reels!");
            return;
        }

        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        machineRunning = true;

        Debug.Log("SLOT MACHINE STARTED!");

        foreach (ReelScroller reel in reels)
        {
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

            if (!anySpinning) break;

            yield return null;
        }

        int result1 = reels[0].ResultIndex;
        int result2 = reels[1].ResultIndex;
        int result3 = reels[2].ResultIndex;

        Debug.Log(
            "RESULTS: " + result1 + ", " +
            result2 + ", " + result3
        );

        if (result1 == result2 && result2 == result3)
        {
            Debug.Log("JACKPOT! ALL SYMBOLS MATCH!");
        }
        else
        {
            Debug.Log("NO WIN! TRY AGAIN!");
        }

        machineRunning = false;
    }
}
