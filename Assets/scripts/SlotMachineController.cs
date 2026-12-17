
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

        Debug.Log("Slot machine spinning!");

        // Start all reels
        foreach (ReelScroller reel in reels)
        {
            reel.StartSpin();
        }

        // Wait until all reels finish
        bool anySpinning = true;

        while (anySpinning)
        {
            anySpinning = false;

            foreach (ReelScroller reel in reels)
            {
                if (reel.IsSpinning)
                {
                    anySpinning = true;
                    break;
                }
            }

            yield return null;
        }

        // Read the three symbol IDs
        int result1 = reels[0].ResultIndex;
        int result2 = reels[1].ResultIndex;
        int result3 = reels[2].ResultIndex;

        Debug.Log(
            "Results: " + result1 + ", " +
            result2 + ", " + result3
        );

        // Check whether all three symbols match
        if (result1 == result2 && result2 == result3)
        {
            Debug.Log("JACKPOT! ALL THREE SYMBOLS MATCH!");
        }
        else
        {
            Debug.Log("No win. Try again!");
        }

        machineRunning = false;
    }
}
