using System.Collections;
using System.Threading;
using UnityEngine;

public class BombFlash : MonoBehaviour
{
    [SerializeField] private Bomb bombScript;
    [SerializeField] private float flashDuration = 0.2f;
    [SerializeField] private float durationBetweenFlashes = 1f;
    [SerializeField] private float bombTimer = 3f;

    private Color white;
    private Color originalColor;
    private SpriteRenderer sr;
    private Coroutine flashRoutine;
    private float timer;
    private float minFlashDur = 0.1f;
    private float maxFlashDur = 1f;
    private bool canFlash;

    public void StartFlashing()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        white = Color.white;

        if (bombScript.timer != 0 && bombScript != null) { bombTimer = bombScript.timer; }

        canFlash = true;
    }

    private void Update()
    {
        if (!canFlash) return;

        timer += Time.deltaTime;

        if (timer >= durationBetweenFlashes && flashRoutine == null)
        {
            timer = 0f;
            flashRoutine = StartCoroutine(waitAndFlash());
        }
    }

    IEnumerator waitAndFlash()
    {
        sr.color = white;
        yield return new WaitForSeconds(flashDuration);
        sr.color = originalColor;
        durationBetweenFlashes = Mathf.Clamp(durationBetweenFlashes - (bombTimer * 0.04f), minFlashDur, maxFlashDur);

        flashRoutine = null;
    }
}
