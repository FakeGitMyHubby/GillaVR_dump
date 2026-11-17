namespace UnityEngine;

[NativeClass("Unity::HingeJoint")]
[NativeHeader("Modules/Physics/HingeJoint.h")]
[RequireComponent(typeof(Rigidbody))]
public class HingeJoint : Joint
{

	public JointLimits limits
	{
		 set { } //Length: 128
	}

	public bool useLimits
	{
		 set { } //Length: 128
	}

	public void set_limits(JointLimits value) { }

	private static void set_limits_Injected(nint _unity_self, in JointLimits value) { }

	public void set_useLimits(bool value) { }

	private static void set_useLimits_Injected(nint _unity_self, bool value) { }

}

