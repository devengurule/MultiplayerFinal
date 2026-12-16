using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    [SerializeField] private float speed;

    private SpriteRenderer sr;
    private float hue;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        hue = (hue + (Time.deltaTime * speed)) % 1;

        sr.color = Color.HSVToRGB(hue, 1, 1);
    }
}
