namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIStyle.h")]
[UsedByNativeCode]
public class RectOffset : Action<MessageType, IPayload>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<string> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ExpressionToTokens>b__14_0(string res) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal nint m_Ptr; //Field offset: 0x10
	private readonly object m_SourceStyle; //Field offset: 0x18

	[NativeProperty("bottom", False, 1)]
	public int bottom
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	public int horizontal
	{
		 get { } //Length: 80
	}

	[NativeProperty("left", False, 1)]
	public int left
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	[NativeProperty("right", False, 1)]
	public int right
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	[NativeProperty("top", False, 1)]
	public int top
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	public int vertical
	{
		 get { } //Length: 80
	}

	public RectOffset() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal RectOffset(object sourceStyle, nint source) { }

	public RectOffset(int left, int right, int top, int bottom) { }

	private void Destroy() { }

	protected override void Finalize() { }

	public int get_bottom() { }

	private static int get_bottom_Injected(nint _unity_self) { }

	public int get_horizontal() { }

	private static int get_horizontal_Injected(nint _unity_self) { }

	public int get_left() { }

	private static int get_left_Injected(nint _unity_self) { }

	public int get_right() { }

	private static int get_right_Injected(nint _unity_self) { }

	public int get_top() { }

	private static int get_top_Injected(nint _unity_self) { }

	public int get_vertical() { }

	private static int get_vertical_Injected(nint _unity_self) { }

	[NativeMethod(IsThreadSafe = True)]
	private static nint InternalCreate() { }

	[NativeMethod(IsThreadSafe = True)]
	private static void InternalDestroy(nint ptr) { }

	public Rect Remove(Rect rect) { }

	private static void Remove_Injected(nint _unity_self, in Rect rect, out Rect ret) { }

	public void set_bottom(int value) { }

	private static void set_bottom_Injected(nint _unity_self, int value) { }

	public void set_left(int value) { }

	private static void set_left_Injected(nint _unity_self, int value) { }

	public void set_right(int value) { }

	private static void set_right_Injected(nint _unity_self, int value) { }

	public void set_top(int value) { }

	private static void set_top_Injected(nint _unity_self, int value) { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	public override string ToString() { }

}

