using UnityEngine;

public class PlayerGameplayUnPossessionState : PlayerGameplayState
{
    private readonly PlayerCharacter _player;
    private readonly IPossessable _station;
    private readonly string _mapToReturn;

    private CameraTransition _transition;
    
    public override string ExpectedActionMap => _station.MapName;
    public override CursorLockMode ExpectedLockMode => _station.CursorLockMode;
    public override bool ExpectedCursorVisible => _station.IsMouseVisible;

    public PlayerGameplayUnPossessionState(StateMachine sm, PlayerCharacter player, IPossessable station, string mapToReturn) : base(sm)
    {
        _player = player;
        _station = station;
        _mapToReturn = mapToReturn;
    }

    public override void OnEnter()
    {
        CameraPose stationPose = BuildStationPose();
        CameraPose playerPose = _player.SavedCameraPose;
        _transition = new CameraTransition(stationPose, playerPose, _station.TransitionDuration);
        _transition.Completed += OnTransitionFinished;
        _player.SetMovementStrategy(new LockedMovement());
        _player.CamController.SetCameraStrategy(_transition);
    }

    public override void Update() { }

    public override void OnExit()
    {
        if (_transition != null) _transition.Completed -= OnTransitionFinished;
    }
    
    private void OnTransitionFinished()
    {
        _player.SetMouseConfiguration(CursorLockMode.Locked, false);
        _player.Input.SwitchCurrentActionMap(_mapToReturn);
        Sm.ChangeState(new PlayerGameplayFreeState(Sm, _player));
    }
    
    private CameraPose BuildStationPose()
    {
        Transform cameraAnchor = _station.CameraAnchor;
        Transform directionAnchor = _station.DirectionAnchor;

        Vector3 direction = directionAnchor.position - cameraAnchor.position;
        Quaternion rotation = Quaternion.LookRotation(direction);

        return new CameraPose(cameraAnchor.position, rotation);
    }
}