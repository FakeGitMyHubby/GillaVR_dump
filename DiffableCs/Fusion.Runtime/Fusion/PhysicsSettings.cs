namespace Fusion;

public struct PhysicsSettings
{
	public bool ForecastEnabled; //Field offset: 0x0
	public bool SetForecastDisabledProxyRigidbodiesToKinematic; //Field offset: 0x1
	public bool SetPhysicsInterpolationToDisabledWhenKinematic; //Field offset: 0x2
	public bool DebugPhysics; //Field offset: 0x3
	public GravityForecast GravityForecast; //Field offset: 0x4
	public float MaxExtrapolationTime; //Field offset: 0x8
	public float MinLinearDetectedError; //Field offset: 0xC
	public float MinAngularDetectedError; //Field offset: 0x10
	public DeadzoneVelocityMode DeadzoneVelocityMode; //Field offset: 0x14
	public float MaxLinearError; //Field offset: 0x18
	public float MaxAngularError; //Field offset: 0x1C
	public float LowCorrectionProgressThreshold; //Field offset: 0x20
	public float HighErrorSimilarityThreshold; //Field offset: 0x24
	public float MaxErrorTotalTime; //Field offset: 0x28
	public float MaxRemoteSleepIgnoreTime; //Field offset: 0x2C
	public PhysicsCorrection ErrorCorrectionType; //Field offset: 0x30
	public float LinearVelCorrectionMul; //Field offset: 0x34
	public float AngularVelCorrectionMul; //Field offset: 0x38
	public float PositionCorrectionLerp; //Field offset: 0x3C
	public float RotationCorrectionLerp; //Field offset: 0x40
	public float Spring; //Field offset: 0x44
	public float Damper; //Field offset: 0x48
	public float MinImpactfulCollisionAlignment; //Field offset: 0x4C
	public float ImpactStartCorrectionTime; //Field offset: 0x50
	public float ImpactCorrectionTimeComplete; //Field offset: 0x54

	public PhysicsSettings() { }

}

