namespace UnityEngine;

[NativeClass("Unity::Joint")]
[NativeHeader("Modules/Physics/Joint.h")]
public class Joint : Component
{

	public Vector3 anchor
	{
		 set { } //Length: 144
	}

	public Vector3 axis
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public Rigidbody connectedBody
	{
		[NativeName("SetConnectedRigidbody")]
		 set { } //Length: 180
	}

	public Vector3 get_axis() { }

	private static void get_axis_Injected(nint _unity_self, out Vector3 ret) { }

	public void set_anchor(Vector3 value) { }

	private static void set_anchor_Injected(nint _unity_self, in Vector3 value) { }

	public void set_axis(Vector3 value) { }

	private static void set_axis_Injected(nint _unity_self, in Vector3 value) { }

	[NativeName("SetConnectedRigidbody")]
	public void set_connectedBody(Rigidbody value) { }

	private static void set_connectedBody_Injected(nint _unity_self, nint value) { }

}

