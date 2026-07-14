using UnityEngine;

public class ButtonPulse : MonoBehaviour
{
    [Header("Настройки пульсации")]
    [SerializeField] private float scaleAmount = 0.08f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private bool startAfterFade = true;
    [SerializeField] private UIFadeIn linkedFade; 

    private Vector3 _baseScale;
    private bool _canPulse;

    private void Awake()
    {
        _baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        _canPulse = !startAfterFade || linkedFade == null;

        if (startAfterFade && linkedFade != null)
            StartCoroutine(WaitForFadeThenPulse());
    }

    private System.Collections.IEnumerator WaitForFadeThenPulse()
    {
        yield return new WaitForSeconds(0.1f);
        _canPulse = true;
    }

    private void Update()
    {
        if (!_canPulse) return;

        float scaleFactor = 1f + Mathf.Sin(Time.time * speed) * scaleAmount;
        transform.localScale = _baseScale * scaleFactor;
    }

    private void OnDisable()
    {
        transform.localScale = _baseScale;
    }
}