namespace UnityEngine;

[NativeHeader("Runtime/Export/Math/Gradient.bindings.h")]
[RequiredByNativeCode]
public class Gradient : Action<string, string, string>
{
	private struct U
	{
		public byte* p8; //Field offset: 0x0
		public uint* p32; //Field offset: 0x0
		public ulong* p64; //Field offset: 0x0
		public ulong i; //Field offset: 0x0

		public U(ushort* p8) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	internal nint m_Ptr; //Field offset: 0x10
	private bool m_RequiresNativeCleanup; //Field offset: 0x18

	public GradientAlphaKey[] alphaKeys
	{
		[FreeFunction("Gradient_Bindings::GetAlphaKeysArray", IsThreadSafe = True, HasExplicitThis = True)]
		 get { } //Length: 364
	}

	public GradientColorKey[] colorKeys
	{
		[FreeFunction("Gradient_Bindings::GetColorKeysArray", IsThreadSafe = True, HasExplicitThis = True)]
		 get { } //Length: 364
		[FreeFunction("Gradient_Bindings::SetColorKeysWithSpan", IsThreadSafe = True, HasExplicitThis = True)]
		 set { } //Length: 240
	}

	[NativeProperty(IsThreadSafe = True)]
	public ColorSpace colorSpace
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	[NativeProperty(IsThreadSafe = True)]
	public GradientMode mode
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	[RequiredByNativeCode]
	public Gradient() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	internal Gradient(nint ptr) { }

	[FreeFunction(Name = "Gradient_Bindings::Cleanup", IsThreadSafe = True, HasExplicitThis = True)]
	private void Cleanup() { }

	private static void Cleanup_Injected(nint _unity_self) { }

	public bool Equals(Gradient other) { }

	public override bool Equals(object o) { }

	[FreeFunction(Name = "Gradient_Bindings::Evaluate", IsThreadSafe = True, HasExplicitThis = True)]
	public Color Evaluate(float time) { }

	private static void Evaluate_Injected(nint _unity_self, float time, out Color ret) { }

	protected override void Finalize() { }

	[FreeFunction("Gradient_Bindings::GetAlphaKeysArray", IsThreadSafe = True, HasExplicitThis = True)]
	public GradientAlphaKey[] get_alphaKeys() { }

	private static void get_alphaKeys_Injected(nint _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction("Gradient_Bindings::GetColorKeysArray", IsThreadSafe = True, HasExplicitThis = True)]
	public GradientColorKey[] get_colorKeys() { }

	private static void get_colorKeys_Injected(nint _unity_self, out BlittableArrayWrapper ret) { }

	public ColorSpace get_colorSpace() { }

	private static ColorSpace get_colorSpace_Injected(nint _unity_self) { }

	public GradientMode get_mode() { }

	private static GradientMode get_mode_Injected(nint _unity_self) { }

	public override int GetHashCode() { }

	[FreeFunction(Name = "Gradient_Bindings::Init", IsThreadSafe = True)]
	private static nint Init() { }

	[FreeFunction("Gradient_Bindings::Internal_Equals", IsThreadSafe = True, HasExplicitThis = True)]
	private bool Internal_Equals(nint other) { }

	private static bool Internal_Equals_Injected(nint _unity_self, nint other) { }

	[FreeFunction("Gradient_Bindings::SetColorKeysWithSpan", IsThreadSafe = True, HasExplicitThis = True)]
	public void set_colorKeys(GradientColorKey[] value) { }

	private static void set_colorKeys_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	public void set_colorSpace(ColorSpace value) { }

	private static void set_colorSpace_Injected(nint _unity_self, ColorSpace value) { }

	public void set_mode(GradientMode value) { }

	private static void set_mode_Injected(nint _unity_self, GradientMode value) { }

	public void SetKeys(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys) { }

	[FreeFunction(Name = "Gradient_Bindings::SetKeysWithSpans", HasExplicitThis = True, IsThreadSafe = True)]
	public void SetKeys(ReadOnlySpan<GradientColorKey> colorKeys, ReadOnlySpan<GradientAlphaKey> alphaKeys) { }

	private static void SetKeys_Injected(nint _unity_self, ref ManagedSpanWrapper colorKeys, ref ManagedSpanWrapper alphaKeys) { }

}

