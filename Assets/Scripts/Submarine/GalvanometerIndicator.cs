using UnityEngine;

public class GalvanometerIndicator : MonoBehaviour
{
    [Header("Indicator Settings")]
    [SerializeField] private float minRotation = -45f;
    [SerializeField] private float maxRotation = 45f;
    [SerializeField] private float smoothSpeed = 10f;

    [Header("Tremble Settings")]
    [SerializeField, Range(0f, 1f)] private float trembleThreshold = 0.9f;
    [SerializeField] private float trembleIntensity = 5f;
    [SerializeField] private float trembleSpeed = 30f;

    [Header("Indicator Components")]
    [SerializeField] private Transform needleTransform;

    [Header("Critical Stress Audio")]
    [SerializeField, Range(0f, 1f)] private float audioWarningThreshold = 0.9f;
    [Tooltip("Active if below umbral")]
    [SerializeField] private bool warnWhenBelowThreshold;
    [SerializeField] private string audioWarningEvent;
    [SerializeField] private string audioWarningStopEvent;
    [SerializeField, Min(0.1f)] private float audioWarningRepeatInterval = 2f;

    [Header("Critical Stress Light")]
    [Tooltip("Changes color depending of umbral")]
    [SerializeField] private LightObject warningLight;
    [SerializeField] private Color warningLightColor = new Color(1f, 0.5f, 0f);

    private float _nextAudioWarningTime;
    private bool _isWarningActive;

    private bool _isLightAlerted;
    private Color _originalLightColor;

    private float _trembleWeight;
    private float _targetRotationX;
    private float _currentRotationX;

    private void Awake()
    {
        _targetRotationX = minRotation;
        _currentRotationX = minRotation;
    }

    private void OnDisable()
    {
        StopWarningAudio();
        SetLightAlert(false);
    }

    public void UpdateIndicator(float currentValue, float originalMin, float originalMax)
    {
        if (Mathf.Approximately(originalMin, originalMax))
        {
            ResetIndicator();
            return;
        }

        float normalizedValue = Mathf.InverseLerp(originalMin, originalMax, currentValue);
        _targetRotationX = Mathf.Lerp(minRotation, maxRotation, normalizedValue);
        _trembleWeight = Mathf.InverseLerp(trembleThreshold, 1f, normalizedValue);

        bool isCritical = warnWhenBelowThreshold
            ? normalizedValue <= audioWarningThreshold
            : normalizedValue >= audioWarningThreshold;

        SetLightAlert(isCritical);

        if (!isCritical)
        {
            StopWarningAudio();
            return;
        }

        if (!string.IsNullOrWhiteSpace(audioWarningEvent) && Time.time >= _nextAudioWarningTime)
        {
            SFXManager.PostEvent(audioWarningEvent, gameObject);
            _nextAudioWarningTime = Time.time + audioWarningRepeatInterval;
            _isWarningActive = true;
        }
    }

    private void SetLightAlert(bool alert)
    {
        if (alert == _isLightAlerted) return;
        _isLightAlerted = alert;

        if (warningLight == null) return;

        if (alert)
        {
            _originalLightColor = warningLight.LightColor;
            warningLight.SetColor(warningLightColor);
        }
        else
        {
            warningLight.SetColor(_originalLightColor);
        }
    }

    private void StopWarningAudio()
    {
        _nextAudioWarningTime = 0f;

        if (!_isWarningActive) return;
        _isWarningActive = false;

        if (!string.IsNullOrWhiteSpace(audioWarningStopEvent))
            SFXManager.PostEvent(audioWarningStopEvent, gameObject);
    }

    private void Update()
    {
        if (needleTransform == null) return;

        _currentRotationX = Mathf.Lerp(_currentRotationX, _targetRotationX, Time.deltaTime * smoothSpeed);
        float finalRotationX = _currentRotationX;

        if (_trembleWeight > 0f)
        {
            float noise = (Mathf.PerlinNoise((Time.time + GetInstanceID()) * trembleSpeed, 0f) - 0.5f) * 2f;
            finalRotationX += noise * trembleIntensity * _trembleWeight;
        }

        needleTransform.localEulerAngles = new Vector3(finalRotationX, 0f, 0f);
    }

    public void ResetIndicator()
    {
        _targetRotationX = minRotation;
        _trembleWeight = 0f;
        StopWarningAudio();
        SetLightAlert(false);
    }
}