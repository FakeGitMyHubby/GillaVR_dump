namespace UnityEngine;

[DefaultMember("Item")]
[NativeHeader("Runtime/Math/AnimationCurve.bindings.h")]
[RequiredByNativeCode]
public class AnimationCurve : Action<Vector4, int>
{
	public enum BurstLogType : int
	{
		Info = null,
		Warning = null,
		Error = null,
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	internal nint m_Ptr; //Field offset: 0x10
	private bool m_RequiresNativeCleanup; //Field offset: 0x18

	public Keyframe Item
	{
		 get { } //Length: 48
	}

	public Keyframe[] keys
	{
		[FreeFunction("AnimationCurveBindings::GetKeysArray", HasExplicitThis = True, IsThreadSafe = True)]
		 get { } //Length: 364
		[FreeFunction("AnimationCurveBindings::SetKeysWithSpan", HasExplicitThis = True, IsThreadSafe = True)]
		 set { } //Length: 240
	}

	public int length
	{
		[NativeMethod("GetKeyCount", IsThreadSafe = True)]
		 get { } //Length: 80
	}

	public AnimationCurve(Keyframe[] keys) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	internal AnimationCurve(nint ptr, bool ownMemory) { }

	[RequiredByNativeCode]
	public AnimationCurve() { }

	[FreeFunction("AnimationCurveBindings::AddKeySmoothTangents", HasExplicitThis = True, IsThreadSafe = True)]
	public int AddKey(float time, float value) { }

	public int AddKey(Keyframe key) { }

	private static int AddKey_Injected(nint _unity_self, float time, float value) { }

	[NativeMethod("AddKey", IsThreadSafe = True)]
	private int AddKey_Internal(Keyframe key) { }

	private static int AddKey_Internal_Injected(nint _unity_self, in Keyframe key) { }

	[FreeFunction("AnimationCurveBindings::ClearKeys", HasExplicitThis = True, IsThreadSafe = True)]
	public void ClearKeys() { }

	private static void ClearKeys_Injected(nint _unity_self) { }

	public void CopyFrom(AnimationCurve other) { }

	public bool Equals(AnimationCurve other) { }

	public override bool Equals(object o) { }

	[NativeMethod(IsThreadSafe = True)]
	public float Evaluate(float time) { }

	private static float Evaluate_Injected(nint _unity_self, float time) { }

	protected override void Finalize() { }

	public Keyframe get_Item(int index) { }

	[FreeFunction("AnimationCurveBindings::GetKeysArray", HasExplicitThis = True, IsThreadSafe = True)]
	public Keyframe[] get_keys() { }

	private static void get_keys_Injected(nint _unity_self, out BlittableArrayWrapper ret) { }

	[NativeMethod("GetKeyCount", IsThreadSafe = True)]
	public int get_length() { }

	private static int get_length_Injected(nint _unity_self) { }

	[FreeFunction("AnimationCurveBindings::GetHashCode", HasExplicitThis = True, IsThreadSafe = True)]
	public override int GetHashCode() { }

	private static int GetHashCode_Injected(nint _unity_self) { }

	[FreeFunction("AnimationCurveBindings::GetKey", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	private Keyframe GetKey(int index) { }

	private static void GetKey_Injected(nint _unity_self, int index, out Keyframe ret) { }

	[FreeFunction("AnimationCurveBindings::Internal_CopyFrom", HasExplicitThis = True, IsThreadSafe = True)]
	private void Internal_CopyFrom(nint other) { }

	private static void Internal_CopyFrom_Injected(nint _unity_self, nint other) { }

	[FreeFunction("AnimationCurveBindings::Internal_Create", IsThreadSafe = True)]
	private static nint Internal_Create(Keyframe[] keys) { }

	private static nint Internal_Create_Injected(ref ManagedSpanWrapper keys) { }

	[FreeFunction("AnimationCurveBindings::Internal_Destroy", IsThreadSafe = True)]
	private static void Internal_Destroy(nint ptr) { }

	[FreeFunction("AnimationCurveBindings::Internal_Equals", HasExplicitThis = True, IsThreadSafe = True)]
	private bool Internal_Equals(nint other) { }

	private static bool Internal_Equals_Injected(nint _unity_self, nint other) { }

	public static AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd) { }

	[FreeFunction("AnimationCurveBindings::MoveKey", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	public int MoveKey(int index, Keyframe key) { }

	private static int MoveKey_Injected(nint _unity_self, int index, in Keyframe key) { }

	[FreeFunction("AnimationCurveBindings::RemoveKey", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	public void RemoveKey(int index) { }

	private static void RemoveKey_Injected(nint _unity_self, int index) { }

	[FreeFunction("AnimationCurveBindings::SetKeysWithSpan", HasExplicitThis = True, IsThreadSafe = True)]
	public void set_keys(Keyframe[] value) { }

	private static void set_keys_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	[FreeFunction("AnimationCurveBindings::SmoothTangents", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	public void SmoothTangents(int index, float weight) { }

	private static void SmoothTangents_Injected(nint _unity_self, int index, float weight) { }

}

