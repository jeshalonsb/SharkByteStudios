using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class HologramFlicker : MonoBehaviour
{
    private TMP_Text text;
    private float timer;

    [SerializeField, Range(0f, 1f)] private float minAlpha = 0.4f;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 1f;
    [SerializeField] private float speed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TMP_Text>();
        Debug.Log(text);
    }

    // Update is called once per frame
    void Update()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);
        text.alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
    }
}
