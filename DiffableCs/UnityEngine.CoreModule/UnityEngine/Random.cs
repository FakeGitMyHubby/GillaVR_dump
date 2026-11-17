namespace UnityEngine;

[NativeHeader("Runtime/Export/Random/Random.bindings.h")]
public static class Random
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__64_0(Object[] changed, nint changedID, nint destroyedID, int changedCount, int destroyedCount, Action<TypeDispatchData> callback) { }

		internal void <.cctor>b__64_1(nint transformed, nint parents, nint localToWorldMatrices, nint positions, nint rotations, nint scales, int count, Action<TransformDispatchData> callback) { }

	}


	public static Vector2 insideUnitCircle
	{
		 get { } //Length: 68
	}

	public static Vector3 insideUnitSphere
	{
		[FreeFunction]
		 get { } //Length: 76
	}

	public static Vector3 onUnitSphere
	{
		[FreeFunction]
		 get { } //Length: 76
	}

	public static Quaternion rotation
	{
		[FreeFunction]
		 get { } //Length: 72
	}

	[StaticAccessor("GetScriptingRand()", 0)]
	public static State state
	{
		 get { } //Length: 68
		 set { } //Length: 64
	}

	public static float value
	{
		[FreeFunction]
		 get { } //Length: 40
	}

	public static Vector2 get_insideUnitCircle() { }

	[FreeFunction]
	public static Vector3 get_insideUnitSphere() { }

	private static void get_insideUnitSphere_Injected(out Vector3 ret) { }

	[FreeFunction]
	public static Vector3 get_onUnitSphere() { }

	private static void get_onUnitSphere_Injected(out Vector3 ret) { }

	[FreeFunction]
	public static Quaternion get_rotation() { }

	private static void get_rotation_Injected(out Quaternion ret) { }

	public static State get_state() { }

	private static void get_state_Injected(out State ret) { }

	[FreeFunction]
	public static float get_value() { }

	[FreeFunction]
	private static void GetRandomUnitCircle(out Vector2 output) { }

	[NativeMethod("SetSeed")]
	[StaticAccessor("GetScriptingRand()", 0)]
	public static void InitState(int seed) { }

	[FreeFunction]
	private static int RandomRangeInt(int minInclusive, int maxExclusive) { }

	public static int Range(int minInclusive, int maxExclusive) { }

	[FreeFunction]
	public static float Range(float minInclusive, float maxInclusive) { }

	public static void set_state(State value) { }

	private static void set_state_Injected(in State value) { }

}

