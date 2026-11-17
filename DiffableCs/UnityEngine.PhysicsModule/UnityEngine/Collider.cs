namespace UnityEngine;

[NativeHeader("Modules/Physics/Collider.h")]
public class Collider : Component
{

	public Rigidbody attachedRigidbody
	{
		[NativeMethod("GetRigidbody")]
		 get { } //Length: 148
	}

	public Bounds bounds
	{
		 get { } //Length: 164
	}

	public bool enabled
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public LayerMask excludeLayers
	{
		 set { } //Length: 132
	}

	public bool isTrigger
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	[NativeMethod("Material")]
	public PhysicsMaterial sharedMaterial
	{
		 get { } //Length: 148
	}

	public Collider() { }

	public Vector3 ClosestPoint(Vector3 position) { }

	private static void ClosestPoint_Injected(nint _unity_self, in Vector3 position, out Vector3 ret) { }

	[NativeMethod("GetRigidbody")]
	public Rigidbody get_attachedRigidbody() { }

	private static nint get_attachedRigidbody_Injected(nint _unity_self) { }

	public Bounds get_bounds() { }

	private static void get_bounds_Injected(nint _unity_self, out Bounds ret) { }

	public bool get_enabled() { }

	private static bool get_enabled_Injected(nint _unity_self) { }

	public bool get_isTrigger() { }

	private static bool get_isTrigger_Injected(nint _unity_self) { }

	public PhysicsMaterial get_sharedMaterial() { }

	private static nint get_sharedMaterial_Injected(nint _unity_self) { }

	public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { }

	private RaycastHit Raycast(Ray ray, float maxDistance, ref bool hasHit) { }

	private static void Raycast_Injected(nint _unity_self, in Ray ray, float maxDistance, ref bool hasHit, out RaycastHit ret) { }

	public void set_enabled(bool value) { }

	private static void set_enabled_Injected(nint _unity_self, bool value) { }

	public void set_excludeLayers(LayerMask value) { }

	private static void set_excludeLayers_Injected(nint _unity_self, in LayerMask value) { }

	public void set_isTrigger(bool value) { }

	private static void set_isTrigger_Injected(nint _unity_self, bool value) { }

}

