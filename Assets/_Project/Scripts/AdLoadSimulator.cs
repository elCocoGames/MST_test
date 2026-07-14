using UnityEngine;
using UnityEngine.UI;

public class AdLoadSimulator : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float loadTime = 5f;

    private float _timer;
    private bool _isAdReady;

    private void OnEnable()
    {
        _timer = 0f;
        _isAdReady = false;
    }

    private void Update()
    {
        if (_isAdReady) return;

        _timer += Time.deltaTime;

        if (_timer >= loadTime)
            _isAdReady = true;
    }

    public void OnButtonClicked()
    {
        if (_isAdReady)
            Debug.Log("Реклама успешно показана");
        else
            Debug.Log("Реклама еще загружается");
    }
}