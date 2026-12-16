using UnityEngine;

public class ExplodeAnimation : MonoBehaviour
{
    public Vector2 peakRadius = Vector2.one;
    [SerializeField] private float expandDuration = 0.19f;
    [SerializeField] private float totalLifetime = 1f;
    public SFX sfxId { private get; set; }

    private float elapsed;

    private void OnEnable()
    {
        elapsed = 0f;
        transform.localScale = new Vector3(0.01f, 0.01f, 1f);
    }

    private void Start()
    {
        GetComponent<AudioSource>().PlayOneShot(GameManager.instance.sfxController.GetAudioClip(sfxId));
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        // 'p' represents the progress of the animation; t represents the rise and fall of the animation.
        // at the beginning, p's value makes t gets bigger, which makes the scaling bigger as well, and as p continues, t flips to being smaller,
        // causing the scaling to shrink, instead.
        float p = expandDuration > 0f ? Mathf.Clamp01(elapsed / expandDuration) : 1f;
        float t = 1f - Mathf.Abs(p * 2f - 1f);

        Vector2 current2D = Vector2.Lerp(Vector2.zero, peakRadius * 2, t);
        transform.localScale = new Vector3(current2D.x, current2D.y, 1f);

        if (elapsed >= totalLifetime)
        {
            Destroy(gameObject);
        }
    }
}
