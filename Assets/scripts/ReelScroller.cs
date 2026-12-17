
using UnityEngine;
using System.Collections;

public class ReelScroller : MonoBehaviour
{
    [Header("Reel Settings")]
    public float speed = 25f;
    public float symbolSpacing = 1.8162f;
    public int symbolCount = 12;
    public int symbolsInPattern = 4;

    public int extraRotations = 3;
    public float stopDuration = 3f;
    public float randomStopDelay = 1f;

    [Header("References")]
    public Transform reelWindowCenter;

    private float baseY;
    private float loopDistance;
    private bool spinning;

    public bool IsSpinning => spinning;

    public int ResultIndex { get; private set; } = -1;
    public Sprite ResultSprite { get; private set; }

    void Start()
    {
        baseY = transform.position.y;
        loopDistance = symbolSpacing * symbolsInPattern;

        if (transform.childCount != symbolCount)
        {
            Debug.LogWarning(name + ": Expected 12 symbols!");
        }
    }

    void Update()
    {
        if (!spinning) return;

        MoveStrip(speed * Time.deltaTime);
    }

    void MoveStrip(float distance)
    {
        Vector3 position = transform.position;

        position.y = baseY +
            Mathf.Repeat(
                position.y + distance - baseY,
                loopDistance
            );

        transform.position = position;
    }

    public void StartSpin()
    {
        if (spinning) return;

        if (reelWindowCenter == null)
        {
            Debug.LogError(name + ": Assign Reel Window Center!");
            return;
        }

        if (transform.childCount != symbolCount) return;

        StartCoroutine(SpinAndStop());
    }

    IEnumerator SpinAndStop()
    {
        spinning = true;
        ResultIndex = -1;
        ResultSprite = null;

        // Independent stopping delay.
        yield return new WaitForSeconds(
            Random.Range(0f, randomStopDelay)
        );

        // Select random symbol.
        int selectedIndex = Random.Range(0, symbolsInPattern);

        Transform selectedSymbol = transform.GetChild(selectedIndex);

        float symbolOffset =
            selectedSymbol.position.y - transform.position.y;

        float targetY =
            reelWindowCenter.position.y - symbolOffset;

        float distance = Mathf.Repeat(
            targetY - transform.position.y,
            loopDistance
        );

        distance += loopDistance * extraRotations;

        float startPhase = transform.position.y - baseY;
        float elapsed = 0f;

        // Smooth deceleration.
        while (elapsed < stopDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / stopDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            float travelled = distance * eased;

            Vector3 position = transform.position;

            position.y = baseY +
                Mathf.Repeat(
                    startPhase + travelled,
                    loopDistance
                );

            transform.position = position;

            yield return null;
        }

        // Final alignment.
        Vector3 finalPosition = transform.position;

        finalPosition.y = baseY +
            Mathf.Repeat(targetY - baseY, loopDistance);

        transform.position = finalPosition;

        // Store actual selected sprite.
        SpriteRenderer symbolRenderer =
            selectedSymbol.GetComponent<SpriteRenderer>();

        if (symbolRenderer != null)
        {
            ResultSprite = symbolRenderer.sprite;
        }
        else
        {
            Debug.LogError(name + ": Selected symbol has no SpriteRenderer!");
        }

        ResultIndex = selectedIndex;

        spinning = false;

        Debug.Log(
            name + " stopped on symbol ID: " + ResultIndex +
            " | Sprite: " +
            (ResultSprite != null ? ResultSprite.name : "NULL")
        );
    }
}
