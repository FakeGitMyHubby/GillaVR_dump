namespace UnityEngine;

[NativeClass("Unity::CharacterJoint")]
[NativeHeader("Modules/Physics/CharacterJoint.h")]
[RequireComponent(typeof(Rigidbody))]
public class CharacterJoint : Joint
{

	public bool enableProjection
	{
		 set { } //Length: 128
	}

	public SoftJointLimit highTwistLimit
	{
		 set { } //Length: 144
	}

	public SoftJointLimit lowTwistLimit
	{
		 set { } //Length: 144
	}

	public float projectionDistance
	{
		 set { } //Length: 136
	}

	public SoftJointLimit swing1Limit
	{
		 set { } //Length: 144
	}

	public SoftJointLimit swing2Limit
	{
		 set { } //Length: 144
	}

	public Vector3 swingAxis
	{
		 set { } //Length: 144
	}

	public void set_enableProjection(bool value) { }

	private static void set_enableProjection_Injected(nint _unity_self, bool value) { }

	public void set_highTwistLimit(SoftJointLimit value) { }

	private static void set_highTwistLimit_Injected(nint _unity_self, in SoftJointLimit value) { }

	public void set_lowTwistLimit(SoftJointLimit value) { }

	private static void set_lowTwistLimit_Injected(nint _unity_self, in SoftJointLimit value) { }

	public void set_projectionDistance(float value) { }

	private static void set_projectionDistance_Injected(nint _unity_self, float value) { }

	public void set_swing1Limit(SoftJointLimit value) { }

	private static void set_swing1Limit_Injected(nint _unity_self, in SoftJointLimit value) { }

	public void set_swing2Limit(SoftJointLimit value) { }

	private static void set_swing2Limit_Injected(nint _unity_self, in SoftJointLimit value) { }

	public void set_swingAxis(Vector3 value) { }

	private static void set_swingAxis_Injected(nint _unity_self, in Vector3 value) { }

}

