namespace Fusion;

public static class NetworkTransformHelpers
{
	public enum BodyInterpolation : int
	{
		None = null,
		Interpolate = null,
		Extrapolate = null,
	}

	private const float _fallingEpsilon = null; //Field offset: 0x0

	public static void ApplyCorrection(NetworkTransform nt, float physicsDt, float physicsFps, AbstractPhysicsBody physicsBody, float timeSinceLastOnCollisionEnter, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot remoteSnapshot, ref KinematicSnapshot extrapolatedSnapshot) { }

	private static Vector3 CalculateAngularVelocity(NetworkTransform nt, in KinematicSnapshot remoteSnapshot, in KinematicSnapshot extrapolatedSnapshot) { }

	private static Vector3 CalculateLinearVelocity(NetworkTransform nt, float physicsFps, in KinematicSnapshot localSnapshot, in KinematicSnapshot extrapolatedSnapshot) { }

	public static void ComputeExtrapolatedSnapshot(NetworkTransform nt, float physicsDt, AbstractPhysicsBody physicsBody, float ticksToExtrapolate, ref KinematicSnapshot local, ref KinematicSnapshot remote, out KinematicSnapshot result) { }

	public static float DefaultStalledErrorCorrectionDetection(NetworkTransform networkTransform, float physicsDt, AbstractPhysicsBody physicsBody, Vector3 previousLocalPosition, Vector3 previousExtrapolatedPosition, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot extrapolatedSnapshot) { }

}

