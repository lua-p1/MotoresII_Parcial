//Estados del Tirador. Los usa su FSM (FSM<ShooterState>) en el ShooterController,
//y cada estado los usa para pasar al siguiente: Patrol -> Aim -> Reload -> Patrol.
public enum ShooterState { Patrol, Aim, Reload }
