namespace UnityEngine;

public class AnimationCurve : T
{
	public enum BurstLogType : int
	{
		Info = null,
		Warning = null,
		Error = null,
	}

	internal nint m_Ptr; //Field offset: 0x10
	private bool m_RequiresNativeCleanup; //Field offset: 0x18

	public Keyframe Item
	{
		 get { } //Length: 48
	}

	public Keyframe[] keys
	{
		 get { } //Length: 364
		 set { } //Length: 240
	}

	public int length
	{
		 get { } //Length: 80
	}

	public AnimationCurve(Keyframe[] keys) { }

	internal AnimationCurve(nint ptr, bool ownMemory) { }

	public AnimationCurve() { }

	public int AddKey(float time, float value) { }

	public int AddKey(Keyframe key) { }

	private static int AddKey_Injected(nint _unity_self, float time, float value) { }

	private int AddKey_Internal(Keyframe key) { }

	private static int AddKey_Internal_Injected(nint _unity_self, in Keyframe key) { }

	public void ClearKeys() { }

	private static void ClearKeys_Injected(nint _unity_self) { }

	public void CopyFrom(AnimationCurve other) { }

	public bool Equals(AnimationCurve other) { }

	public override bool Equals(object o) { }

	public float Evaluate(float time) { }

	private static float Evaluate_Injected(nint _unity_self, float time) { }

	protected override void Finalize() { }

	public Keyframe get_Item(int index) { }

	public Keyframe[] get_keys() { }

	private static void get_keys_Injected(nint _unity_self, out BlittableArrayWrapper ret) { }

	public int get_length() { }

	private static int get_length_Injected(nint _unity_self) { }

	public override int GetHashCode() { }

	private static int GetHashCode_Injected(nint _unity_self) { }

	private Keyframe GetKey(int index) { }

	private static void GetKey_Injected(nint _unity_self, int index, out Keyframe ret) { }

	private void Internal_CopyFrom(nint other) { }

	private static void Internal_CopyFrom_Injected(nint _unity_self, nint other) { }

	private static nint Internal_Create(Keyframe[] keys) { }

	private static nint Internal_Create_Injected(ref ManagedSpanWrapper keys) { }

	private static void Internal_Destroy(nint ptr) { }

	private bool Internal_Equals(nint other) { }

	private static bool Internal_Equals_Injected(nint _unity_self, nint other) { }

	public static AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd) { }

	public int MoveKey(int index, Keyframe key) { }

	private static int MoveKey_Injected(nint _unity_self, int index, in Keyframe key) { }

	public void RemoveKey(int index) { }

	private static void RemoveKey_Injected(nint _unity_self, int index) { }

	public void set_keys(Keyframe[] value) { }

	private static void set_keys_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	public void SmoothTangents(int index, float weight) { }

	private static void SmoothTangents_Injected(nint _unity_self, int index, float weight) { }

}

