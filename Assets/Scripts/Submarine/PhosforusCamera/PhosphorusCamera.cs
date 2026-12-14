using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PhosphorusCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PeriscopeCameraAnchorSO periscopeCameraAnchorSo;
    [SerializeField] private Camera exteriorCamera;

    [Header("Edge Rotation Settings")]
    [Tooltip("Speed Rotation per seconds.")]
    [SerializeField] private float rotationSpeed = 45f;
    [Tooltip("Fraction active for rotation. 0.1 = 10% of the screen width/height.")]
    [Range(0.01f, 0.3f)]
    [SerializeField] private float edgeThreshold = 0.1f;
    [SerializeField] private float verticalClamp = 70f;
    [Tooltip("Camera maximum rotation speed for smoothness. Higher Values = Less Inertia.")]
    [SerializeField] private float rotationSmoothness = 8f; 
    
    [Header("Photo Detection")]
    [SerializeField] private float photoDetectionRange = 150f;
    [Tooltip("Layer for Photographed elements.")]
    [SerializeField] private LayerMask photoDetectionMask;
    [Tooltip("Layers that block vision.")]
    [SerializeField] private LayerMask photoOcclusionMask;

    private readonly Collider[] _photoHits = new Collider[128];
    private readonly Plane[] _frustumPlanes = new Plane[6];
    
    public float PhotoDetectionRange => photoDetectionRange;
    public Camera ExteriorCamera => exteriorCamera;
    
    private float _currentVelocityX;
    private float _currentVelocityY;
    
    [Header("Sequence Timings")]
    [SerializeField] private float flashFadeInDuration = 0.05f;
    [SerializeField] private float whiteScreenDuration = 0.15f;
    [SerializeField] private float exteriorCameraDuration = 2.0f;
    [SerializeField] private float finalFadeOutDuration = 0.75f;

    [Header("Energy Consumption")]
    [SerializeField] private float energyConsumption = 5f;
    
    [Header("Reset Settings")]
    [SerializeField] private float resetDuration = 0.5f;

    private bool _isResettingCamera;

    private EnergyStatus _energyStatus = EnergyStatus.Full;
    private bool _isProcessingPhoto;
    private bool _isPossessingCamera;
    private bool _hasRegisteredEnergyConsumption;
    private bool _hasStoredInitialRotation;

    private float _initialYaw;
    private float _initialPitch;
    private float _yaw;
    private float _pitch;
    private Coroutine _photoSequenceRoutine;
    private Coroutine _resetCameraRoutine;
    private double _nextPhotoTime;

    public bool IsPossessed => _isPossessingCamera;
    public float CurrentYaw => Mathf.Repeat(_yaw, 360f);
    public float CurrentPitch => -_pitch;
    public bool IsProcessingPhoto => _isProcessingPhoto;
    public float CooldownRemaining => Mathf.Max(0f, (float)(_nextPhotoTime - Time.timeAsDouble));
    public bool IsBatteryEmpty => _energyStatus == EnergyStatus.Empty;

    private void Start()
    {
        if (exteriorCamera != null)
        {
            exteriorCamera.enabled = false;
            StoreInitialRotation();
        }
        else Log.Warning("[PhosphorusCamera]: No Exterior Camera");

        if (periscopeCameraAnchorSo != null) periscopeCameraAnchorSo.phosphorusCameraComponent = this;
        else Log.Warning("[PhosphorusCamera]: No PeriscopeCameraAnchor");
    }
    
    private void StoreInitialRotation()
    {
        if (_hasStoredInitialRotation) return;

        Vector3 rotation = exteriorCamera.transform.eulerAngles;
        _initialYaw = rotation.y;
        _initialPitch = rotation.x > 180f ? rotation.x - 360f : rotation.x;
        _hasStoredInitialRotation = true;
    }
    
    private void Update()
    {
        if (_isPossessingCamera && !_isResettingCamera) HandleEdgeRotation();
    }
    
    private void OnEnable() => GameEventChannel<OnEnergyStatusChange>.OnEventRaised += UpdateEnergyStatus;

    private void OnDisable()
    {
        CancelCameraReset();
        CancelPhotoSequence();
        GameEventChannel<OnEnergyStatusChange>.OnEventRaised -= UpdateEnergyStatus;
    }

    private void HandleEdgeRotation()
    {
        if (Mouse.current == null) return;
        
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        
        float viewportX = mousePosition.x / Screen.width;
        float viewportY = mousePosition.y / Screen.height;

        float directionX = 0f;
        float directionY = 0f;
        
        if (viewportX >= 0f && viewportX <= 1f)
        {
            if (viewportX < edgeThreshold) directionX = -1f;
            else if (viewportX > 1f - edgeThreshold) directionX = 1f;
        }

        if (viewportY >= 0f && viewportY <= 1f)
        {
            if (viewportY < edgeThreshold) directionY = 1f; 
            else if (viewportY > 1f - edgeThreshold) directionY = -1f; 
        }
        
        float targetVelocityX = directionX * rotationSpeed;
        float targetVelocityY = directionY * rotationSpeed;

        _currentVelocityX = Mathf.Lerp(_currentVelocityX, targetVelocityX, rotationSmoothness * Time.deltaTime);
        _currentVelocityY = Mathf.Lerp(_currentVelocityY, targetVelocityY, rotationSmoothness * Time.deltaTime);
        
        if (Mathf.Abs(_currentVelocityX) < 0.01f) _currentVelocityX = 0f;
        if (Mathf.Abs(_currentVelocityY) < 0.01f) _currentVelocityY = 0f;
        
        if (_currentVelocityX != 0f || _currentVelocityY != 0f)
        {
            _yaw += _currentVelocityX * Time.deltaTime;
            _pitch += _currentVelocityY * Time.deltaTime;
            _pitch = Mathf.Clamp(_pitch, -verticalClamp, verticalClamp);
            exteriorCamera.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }
    }

    private void UpdateEnergyStatus(OnEnergyStatusChange newStatus)
    {
        _energyStatus = newStatus.energyStatus;
        if (_energyStatus == EnergyStatus.Empty)
        {
            CancelPhotoSequence();

            if (_isPossessingCamera && periscopeCameraAnchorSo.flashComponent != null)
                periscopeCameraAnchorSo.flashComponent.SetOverlayColor(Color.black, 1f);
        }
    }

    public bool CanTakePhoto() => _energyStatus != EnergyStatus.Empty && !_isProcessingPhoto
        && CooldownRemaining <= 0f;

    public void TryTakePhoto()
    {
        if (!CanTakePhoto()) return;

        // Leaving the periscope cancels the visual sequence, so track the cooldown independently.
        _nextPhotoTime = Time.timeAsDouble
            + (flashFadeInDuration + whiteScreenDuration + exteriorCameraDuration + finalFadeOutDuration);
        SFXManager.PostEvent("Start_PhosphorusCameraFlash_Event", gameObject);
        _photoSequenceRoutine = StartCoroutine(PhotoSequenceRoutine());
    }
    
    private IEnumerator PhotoSequenceRoutine()
    {
        _isProcessingPhoto = true;
        StartEnergyConsumption();
        PeriscopeFlash3D flash = periscopeCameraAnchorSo.flashComponent;
        
        if (flash != null) flash.SetOverlayColor(Color.black, 1f);
        
        float timer = 0f;
        while (timer < flashFadeInDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / flashFadeInDuration;
            if (flash != null) flash.SetOverlayColor(Color.white, Mathf.SmoothStep(0f, 1f, progress));
            yield return null;
        }
        if (flash != null) flash.SetOverlayColor(Color.white, 1f);
        CapturePhotographedElements(); 
        float whiteScreenTimer = 0f;
        while (whiteScreenTimer < whiteScreenDuration)
        {
            whiteScreenTimer += Time.deltaTime;
            yield return null;
        }
        if (flash != null) flash.SetOverlayAlpha(0f);

        float exteriorCameraTimer = 0f;
        while (exteriorCameraTimer < exteriorCameraDuration)
        {
            exteriorCameraTimer += Time.deltaTime;
            yield return null;
        }

        timer = 0f;
        while (timer < finalFadeOutDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / finalFadeOutDuration;
            if (flash != null) flash.SetOverlayColor(Color.black, Mathf.SmoothStep(0f, 1f, progress));
            yield return null;
        }
        if (flash != null) flash.SetOverlayColor(Color.black, 1f);
        
        StopEnergyConsumption();
        _isProcessingPhoto = false;
        _photoSequenceRoutine = null;
    }
    
    private void CancelPhotoSequence()
    {
        if (_photoSequenceRoutine != null)
        {
            StopCoroutine(_photoSequenceRoutine);
            _photoSequenceRoutine = null;
        }

        StopEnergyConsumption();
        _isProcessingPhoto = false;
    }

    public void EnableCamera()
    {
        if (periscopeCameraAnchorSo.playerCamera != null) 
        {
            if (exteriorCamera != null) exteriorCamera.targetTexture = periscopeCameraAnchorSo.playerCamera.targetTexture; 
            periscopeCameraAnchorSo.playerCamera.enabled = false;
        }
        if (exteriorCamera != null) exteriorCamera.enabled = true; 
        if (periscopeCameraAnchorSo.flashComponent != null) periscopeCameraAnchorSo.flashComponent.SetOverlayColor(Color.black, 1f);

        StoreInitialRotation();

        Vector3 rotation = exteriorCamera.transform.eulerAngles;
        _yaw = rotation.y;
        _pitch = rotation.x;
        if (_pitch > 180f) _pitch -= 360f;
    }

    public void StartCameraReset()
    {
        if (exteriorCamera == null) return;

        if (_resetCameraRoutine != null) StopCoroutine(_resetCameraRoutine);
        _resetCameraRoutine = StartCoroutine(CameraResetRoutine());
    }

    private IEnumerator CameraResetRoutine()
    {
        _isResettingCamera = true;

        _currentVelocityX = 0f;
        _currentVelocityY = 0f;

        float startYaw = _yaw;
        float startPitch = _pitch;

        float yawDelta = Mathf.DeltaAngle(startYaw, _initialYaw);
        float pitchDelta = _initialPitch - startPitch;

        float timer = 0f;
        while (timer < resetDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / resetDuration);

            _yaw = startYaw + yawDelta * t;
            _pitch = startPitch + pitchDelta * t;
            exteriorCamera.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);

            yield return null;
        }
        
        _yaw = startYaw + yawDelta;
        _pitch = _initialPitch;
        exteriorCamera.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);

        _isResettingCamera = false;
        _resetCameraRoutine = null;
    }
    
    private void CancelCameraReset()
    {
        if (_resetCameraRoutine != null)
        {
            StopCoroutine(_resetCameraRoutine);
            _resetCameraRoutine = null;
        }
        _isResettingCamera = false;
    }

    public void ForceDisable()
    {
        CancelPhotoSequence();

        if (exteriorCamera != null)
        {
            exteriorCamera.targetTexture = null;
            exteriorCamera.enabled = false;
        }

        if (periscopeCameraAnchorSo.playerCamera != null)
            periscopeCameraAnchorSo.playerCamera.enabled = true;

        if (periscopeCameraAnchorSo.flashComponent != null)
            periscopeCameraAnchorSo.flashComponent.SetOverlayAlpha(0f);
    }

    public void BeginPeriscopeControl() => _isPossessingCamera = true;
    public void EndPeriscopeControl() => _isPossessingCamera = false;
    
    /// <summary>
    /// Fills with colliders of visible objects
    /// </summary>
    public int GetVisibleElements(List<Collider> results, bool includePhotographed = false)
    {
        results.Clear();
        if (exteriorCamera == null) return 0;

        GeometryUtility.CalculateFrustumPlanes(exteriorCamera, _frustumPlanes);
        Vector3 cameraPosition = exteriorCamera.transform.position;

        int count = Physics.OverlapSphereNonAlloc(cameraPosition, photoDetectionRange, _photoHits,
            photoDetectionMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Collider hit = _photoHits[i];
            if (!hit.TryGetComponent(out WorldMapCollisionElement element)) continue;
            if (!includePhotographed && element.IsPhotographed) continue;
            if (!IsColliderVisible(hit, cameraPosition)) continue;

            results.Add(hit);
        }
        return results.Count;
    }
    
    private bool IsColliderVisible(Collider hit, Vector3 cameraPosition)
    {
        if (!GeometryUtility.TestPlanesAABB(_frustumPlanes, hit.bounds)) return false;

        if (photoOcclusionMask.value != 0
            && Physics.Linecast(cameraPosition, hit.bounds.center, photoOcclusionMask, QueryTriggerInteraction.Ignore))
            return false;

        return true;
    }
    
    private void CapturePhotographedElements()
    {
        if (exteriorCamera == null) return;

        GeometryUtility.CalculateFrustumPlanes(exteriorCamera, _frustumPlanes);
        Vector3 cameraPosition = exteriorCamera.transform.position;

        int count = Physics.OverlapSphereNonAlloc(cameraPosition, photoDetectionRange, _photoHits,
            photoDetectionMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Collider hit = _photoHits[i];
            if (!hit.TryGetComponent(out WorldMapCollisionElement element) || element.IsPhotographed) continue;
            if (!IsColliderVisible(hit, cameraPosition)) continue;

            element.MarkAsPhotographed();
            Log.Info($"[PhosphorusCamera] Photographed: {element.name}");
        }
    }

    private void StartEnergyConsumption()
    {
        if (_hasRegisteredEnergyConsumption)
        {
            return;
        }

        _hasRegisteredEnergyConsumption = true;
        GameEventChannel<OnEnergyConsumption>.RaiseEvent(new OnEnergyConsumption(energyConsumption, true));
        Log.Info($"[PhosphorusCamera] Energy consumption registered: {energyConsumption}");
    }

    private void StopEnergyConsumption()
    {
        if (!_hasRegisteredEnergyConsumption)
        {
            return;
        }

        _hasRegisteredEnergyConsumption = false;
        GameEventChannel<OnEnergyConsumption>.RaiseEvent(new OnEnergyConsumption(energyConsumption, false));
        Log.Info($"[PhosphorusCamera] Energy consumption relieved: {energyConsumption}");
    }
}
