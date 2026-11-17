namespace Fusion;

public struct PhysicsSettings
{
	[InlineHelp]
	[Space]
	public bool ForecastEnabled; //Field offset: 0x0
	[InlineHelp]
	public bool SetForecastDisabledProxyRigidbodiesToKinematic; //Field offset: 0x1
	[InlineHelp]
	public bool SetPhysicsInterpolationToDisabledWhenKinematic; //Field offset: 0x2
	[InlineHelp]
	public bool DebugPhysics; //Field offset: 0x3
	[InlineHelp]
	public GravityForecast GravityForecast; //Field offset: 0x4
	[InlineHelp]
	public float MaxExtrapolationTime; //Field offset: 0x8
	[InlineHelp]
	public float MinLinearDetectedError; //Field offset: 0xC
	[InlineHelp]
	public float MinAngularDetectedError; //Field offset: 0x10
	[InlineHelp]
	public DeadzoneVelocityMode DeadzoneVelocityMode; //Field offset: 0x14
	[InlineHelp]
	public float MaxLinearError; //Field offset: 0x18
	[InlineHelp]
	public float MaxAngularError; //Field offset: 0x1C
	[InlineHelp]
	public float LowCorrectionProgressThreshold; //Field offset: 0x20
	[InlineHelp]
	public float HighErrorSimilarityThreshold; //Field offset: 0x24
	[InlineHelp]
	public float MaxErrorTotalTime; //Field offset: 0x28
	[InlineHelp]
	public float MaxRemoteSleepIgnoreTime; //Field offset: 0x2C
	[InlineHelp]
	public PhysicsCorrection ErrorCorrectionType; //Field offset: 0x30
	[DrawIf("ErrorCorrectionType", 1, 3, 1)]
	[InlineHelp]
	public float LinearVelCorrectionMul; //Field offset: 0x34
	[InlineHelp]
	public float AngularVelCorrectionMul; //Field offset: 0x38
	[DrawIf("ErrorCorrectionType", 1, 0, 1)]
	[InlineHelp]
	public float PositionCorrectionLerp; //Field offset: 0x3C
	[InlineHelp]
	public float RotationCorrectionLerp; //Field offset: 0x40
	[DrawIf("ErrorCorrectionType", 2, 0, 1)]
	[InlineHelp]
	public float Spring; //Field offset: 0x44
	[DrawIf("ErrorCorrectionType", 2, 0, 1)]
	[InlineHelp]
	public float Damper; //Field offset: 0x48
	[InlineHelp]
	[Range(0, 1)]
	public float MinImpactfulCollisionAlignment; //Field offset: 0x4C
	[InlineHelp]
	public float ImpactStartCorrectionTime; //Field offset: 0x50
	[InlineHelp]
	public float ImpactCorrectionTimeComplete; //Field offset: 0x54

	public PhysicsSettings() { }

}

