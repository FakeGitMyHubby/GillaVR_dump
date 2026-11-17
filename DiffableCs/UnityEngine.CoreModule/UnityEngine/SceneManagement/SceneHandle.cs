namespace UnityEngine.SceneManagement;

[NativeClass("UnitySceneHandle")]
[NativeHeader("Runtime/SceneManager/UnitySceneHandle.h")]
[UsedByNativeCode]
public struct SceneHandle : T, AlignOfHelper<UnsafeList<UnsafeList<float4x4>>>
{
	internal EntityId m_Value; //Field offset: 0x0

	public override bool Equals(object obj) { }

	public bool Equals(SceneHandle other) { }

	public override int GetHashCode() { }

	public ulong GetRawData() { }

	public static bool op_Equality(SceneHandle left, SceneHandle right) { }

	public static bool op_Inequality(SceneHandle left, SceneHandle right) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

