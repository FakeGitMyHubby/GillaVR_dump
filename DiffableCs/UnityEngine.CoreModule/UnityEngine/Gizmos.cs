namespace UnityEngine;

[NativeHeader("Runtime/Export/Gizmos/Gizmos.bindings.h")]
[StaticAccessor("GizmoBindings", 2)]
public sealed class Gizmos
{

	public static Color color
	{
		 set { } //Length: 68
	}

	public static Matrix4x4 matrix
	{
		 set { } //Length: 60
	}

	[NativeMethod(ThrowsException = True)]
	public static void DrawIcon(Vector3 center, string name, bool allowScaling, Color tint) { }

	private static void DrawIcon_Injected(in Vector3 center, ref ManagedSpanWrapper name, bool allowScaling, in Color tint) { }

	[NativeMethod(ThrowsException = True)]
	public static void DrawLine(Vector3 from, Vector3 to) { }

	private static void DrawLine_Injected(in Vector3 from, in Vector3 to) { }

	public static void DrawRay(Vector3 from, Vector3 direction) { }

	[NativeMethod(ThrowsException = True)]
	public static void DrawWireCube(Vector3 center, Vector3 size) { }

	private static void DrawWireCube_Injected(in Vector3 center, in Vector3 size) { }

	[NativeMethod(ThrowsException = True)]
	public static void DrawWireSphere(Vector3 center, float radius) { }

	private static void DrawWireSphere_Injected(in Vector3 center, float radius) { }

	public static void set_color(Color value) { }

	private static void set_color_Injected(in Color value) { }

	public static void set_matrix(Matrix4x4 value) { }

	private static void set_matrix_Injected(in Matrix4x4 value) { }

}

