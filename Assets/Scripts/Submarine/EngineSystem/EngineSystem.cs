using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class EngineSystem : MonoBehaviour
{
    public event Action OnEngineStartedEvent;
    public event Action OnEngineStoppedEvent;
    public event Action TemperatureChanged;

    [Header("Startup")]
    [SerializeField] private float startupTime = 3f;
    [SerializeField] private LeverPullStation navigationLeverPull;

    [Header("Temperature")]
    [SerializeField] private float currentTemperature = 0f;
    [SerializeField] private float criticalTemperature = 85f;
    [SerializeField] private float maxTemperature = 100f;
    [SerializeField] private float temperatureIncreaseAmount = 1f;
    [SerializeField] private float temperatureIncreaseInterval = 5f;
    [SerializeField] private GalvanometerIndicator temperatureIndicator;

    [Header("Cooling")]
    [SerializeField] private float coolingAmount = 2f;
    [SerializeField, Range(0f, 100f)] private float repairedTemperature = 50f;
    
    [Header("Audio")]
    [SerializeField] private string engineStartAudioEvent = "Start_Motor_Engine";
    [SerializeField] private string engineStopAudioEvent = "Stop_Motor_Engine";
    [SerializeField] private string engineOverheatAudioEvent = "Play_Engine_Overheat_Power_Down";

    private EngineState _currentState = EngineState.Off;
    private Coroutine _engineStartingCoroutine;
    private Coroutine _temperatureCoroutine;

    public float TemperatureFraction => Mathf.InverseLerp(0f, maxTemperature, currentTemperature);
    public bool IsTemperatureCritical => currentTemperature >= criticalTemperature;

    #region UnityFunctions

    private void Start()
    {
        UpdateTemperatureFeedback();

        if (navigationLeverPull != null)
        {
            navigationLeverPull.onActivation += TryStartEngine;
            navigationLeverPull.onDeactivation += StopEngine;
        }
    }
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f2Key.wasPressedThisFrame)
        {
            currentTemperature = maxTemperature;

            Debug.Log($"[ENGINE TEST] Temperature forced to {currentTemperature}%");

            CheckTemperature();
        }
    }
    
    private void OnDestroy()
    {
        if (navigationLeverPull != null)
        {
            navigationLeverPull.onActivation -= TryStartEngine;
            navigationLeverPull.onDeactivation -= StopEngine;
        }
    }
    #endregion

    private void TryStartEngine()
    {
        Log.Info($"[ENGINE] Start requested | Current State: {_currentState}");
        if (_currentState != EngineState.Off)
        {
            Log.Info("[ENGINE] Start denied. Engine is not in OFF state.");
            return;
        }
        _engineStartingCoroutine = StartCoroutine(StartEngineRoutine());
    }

    private IEnumerator StartEngineRoutine()
    {
        _currentState = EngineState.Starting;
        Log.Info($"[ENGINE] Status changed -> STARTING ({startupTime}s startup)");
        yield return new WaitForSeconds(startupTime);

        _currentState = EngineState.Operative;
        Log.Info("[ENGINE] Status changed -> OPERATIVE");
        SFXManager.PostEvent(engineStartAudioEvent, gameObject);

        OnEngineStartedEvent?.Invoke();

        _temperatureCoroutine = StartCoroutine(TemperatureRoutine());

        GameEventChannel<OnEngineStateChanged>.RaiseEvent(new OnEngineStateChanged { State = EngineState.Operative, SpeedMultiplier = 1f });
    }

    private IEnumerator TemperatureRoutine()
    {
        while (_currentState == EngineState.Operative || _currentState == EngineState.Degraded)
        {
            yield return new WaitForSeconds(temperatureIncreaseInterval);
            currentTemperature += temperatureIncreaseAmount;
            Log.Info($"Engine Temperature: {currentTemperature}%");
            CheckTemperature();
        }
    }

    private void CheckTemperature()
    {
        Log.Info($"[ENGINE] Temperature: {currentTemperature}%");
        if (currentTemperature >= maxTemperature)
        {
            Log.Info("[ENGINE] Maximum temperature reached.");
            BreakEngine();
            return;
        }

        UpdateTemperatureFeedback();
        if (IsTemperatureCritical)
        {
            Log.Info("[ENGINE] Critical temperature reached.");
            EnterDegradedState();
        }
    }

    private void EnterDegradedState()
    {
        if (_currentState == EngineState.Degraded) return;
        _currentState = EngineState.Degraded;

        GameEventChannel<OnEngineStateChanged>.RaiseEvent(new OnEngineStateChanged { State = EngineState.Degraded, SpeedMultiplier = 0.6f });
        Log.Info("[ENGINE] Status changed -> DEGRADED");
    }

    [ContextMenu("Force Break Engine")]
    public void BreakEngine()
    {
        currentTemperature = maxTemperature;
        SFXManager.PostEvent(engineOverheatAudioEvent, gameObject);
        _currentState = EngineState.Broken;
        UpdateTemperatureFeedback();

        GameEventChannel<OnEngineStateChanged>.RaiseEvent(new OnEngineStateChanged { State = EngineState.Broken, SpeedMultiplier = 0f });

        if (_temperatureCoroutine != null)
        {
            StopCoroutine(_temperatureCoroutine);
            _temperatureCoroutine = null;
        }

        OnEngineStoppedEvent?.Invoke(); // Avisamos que el motor se detuvo (por rotura)

        Log.Info("[ENGINE] Status changed -> BROKEN");
    }

    private void StopEngine()
    {
        _currentState = EngineState.Off;

        GameEventChannel<OnEngineStateChanged>.RaiseEvent(new OnEngineStateChanged { State = EngineState.Off, SpeedMultiplier = 0f });

        if (_temperatureCoroutine != null)
        {
            StopCoroutine(_temperatureCoroutine);
            _temperatureCoroutine = null;
        }
        if (_engineStartingCoroutine != null)
        {
            StopCoroutine(_engineStartingCoroutine);
            _engineStartingCoroutine = null;
        }

        SFXManager.PostEvent(engineStopAudioEvent, gameObject);

        OnEngineStoppedEvent?.Invoke(); // Avisamos que el motor se detuvo

        Log.Info("[ENGINE] Status changed -> OFF");
    }

    public void CoolEngine()
    {
        if (_currentState == EngineState.Off || _currentState == EngineState.Broken)
        {
            Log.Info("[ENGINE] Cooling ignored. Engine is OFF or BROKEN.");
            return;
        }
        currentTemperature -= coolingAmount;
        currentTemperature = Mathf.Max(0f, currentTemperature);
        UpdateTemperatureFeedback();
        Log.Info($"[ENGINE] Cooling active. Temperature: {currentTemperature}%");
    }

    private void UpdateTemperatureFeedback()
    {
        if (temperatureIndicator != null)
            temperatureIndicator.UpdateIndicator(currentTemperature, 0f, maxTemperature);
        TemperatureChanged?.Invoke();
    }

    public bool CanBeCooled() => _currentState != EngineState.Off && _currentState != EngineState.Broken;

    public bool IsRunning() => _currentState == EngineState.Operative || _currentState == EngineState.Degraded;
    public bool IsBroken() => _currentState == EngineState.Broken;

    public void RestartEngine()
    {
        if (_currentState != EngineState.Broken)
        {
            Log.Info("[ENGINE] Restart ignored. Engine is not broken.");
            return;
        }
        Log.Info("[ENGINE] Restart button pressed.");
        Log.Info("[ENGINE] Repairing engine...");

        currentTemperature = Mathf.Clamp(repairedTemperature, 0f, maxTemperature);
        _currentState = EngineState.Off;
        UpdateTemperatureFeedback();
        Log.Info($"[ENGINE] Temperature restored to {currentTemperature}%");
        Log.Info("[ENGINE] Status changed -> OFF");
        Log.Info("[ENGINE] Engine repaired. Pull the navigation lever to start it again.");
        if (_temperatureCoroutine != null)
        {
            StopCoroutine(_temperatureCoroutine);
            _temperatureCoroutine = null;
        }
        if (_engineStartingCoroutine != null)
        {
            StopCoroutine(_engineStartingCoroutine);
            _engineStartingCoroutine = null;
        }
        if (navigationLeverPull != null) navigationLeverPull.SetActive(false);
        GameEventChannel<OnEngineStateChanged>.RaiseEvent(new OnEngineStateChanged { State = EngineState.Off, SpeedMultiplier = 0f });
        SFXManager.PostEvent(engineStopAudioEvent, gameObject);
        Log.Info("[ENGINE] Repair complete. Pull the navigation lever to start the engine.");
    }
}
