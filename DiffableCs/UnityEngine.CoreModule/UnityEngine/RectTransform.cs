namespace UnityEngine;

[NativeClass("UI::RectTransform")]
[NativeHeader("Runtime/Transform/RectTransform.h")]
[UIModuleHelpURL("class-RectTransform")]
public sealed class RectTransform : Transform
{
	public enum Axis : int
	{
		Horizontal = null,
		Vertical = null,
	}

	private class ScriptingCoreDebugForIl2AndMonoCpp : AlignOfHelper<UnsafeList<DrawInstance>>
	{

		public ScriptingCoreDebugForIl2AndMonoCpp() { }

		public void Assert(bool condition) { }

		public void AssertMsg(bool condition, string message) { }

		public bool IsDiagnosticSwitchEnabled(string name) { }

		public void Log(string message) { }

		public void LogError(string message) { }

		public bool RunAssemblyLoadContextLeakDetection(List<nint> assemblyLoadContextWeakHandles) { }

	}

	[CompilerGenerated]
	private static ReapplyDrivenProperties reapplyDrivenProperties; //Field offset: 0x0

	public static event ReapplyDrivenProperties reapplyDrivenProperties
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public Vector2 anchoredPosition
	{
		 get { } //Length: 128
		 set { } //Length: 124
	}

	public Vector3 anchoredPosition3D
	{
		 set { } //Length: 48
	}

	public Vector2 anchorMax
	{
		 get { } //Length: 128
		 set { } //Length: 124
	}

	public Vector2 anchorMin
	{
		 get { } //Length: 128
		 set { } //Length: 124
	}

	public Vector2 offsetMax
	{
		 get { } //Length: 160
		 set { } //Length: 252
	}

	public Vector2 offsetMin
	{
		 get { } //Length: 84
		 set { } //Length: 244
	}

	public Vector2 pivot
	{
		 get { } //Length: 128
		 set { } //Length: 124
	}

	public Rect rect
	{
		 get { } //Length: 140
	}

	public bool sendChildDimensionsChange
	{
		 set { } //Length: 120
	}

	public Vector2 sizeDelta
	{
		 get { } //Length: 128
		 set { } //Length: 124
	}

	public RectTransform() { }

	[CompilerGenerated]
	public static void add_reapplyDrivenProperties(ReapplyDrivenProperties value) { }

	public Vector2 get_anchoredPosition() { }

	private static void get_anchoredPosition_Injected(nint _unity_self, out Vector2 ret) { }

	public Vector2 get_anchorMax() { }

	private static void get_anchorMax_Injected(nint _unity_self, out Vector2 ret) { }

	public Vector2 get_anchorMin() { }

	private static void get_anchorMin_Injected(nint _unity_self, out Vector2 ret) { }

	public Vector2 get_offsetMax() { }

	public Vector2 get_offsetMin() { }

	public Vector2 get_pivot() { }

	private static void get_pivot_Injected(nint _unity_self, out Vector2 ret) { }

	public Rect get_rect() { }

	private static void get_rect_Injected(nint _unity_self, out Rect ret) { }

	public Vector2 get_sizeDelta() { }

	private static void get_sizeDelta_Injected(nint _unity_self, out Vector2 ret) { }

	public void GetLocalCorners(Vector3[] fourCornersArray) { }

	private Vector2 GetParentSize() { }

	public void GetWorldCorners(Vector3[] fourCornersArray) { }

	[CompilerGenerated]
	public static void remove_reapplyDrivenProperties(ReapplyDrivenProperties value) { }

	[RequiredByNativeCode]
	internal static void SendReapplyDrivenProperties(RectTransform driven) { }

	public void set_anchoredPosition(Vector2 value) { }

	private static void set_anchoredPosition_Injected(nint _unity_self, in Vector2 value) { }

	public void set_anchoredPosition3D(Vector3 value) { }

	public void set_anchorMax(Vector2 value) { }

	private static void set_anchorMax_Injected(nint _unity_self, in Vector2 value) { }

	public void set_anchorMin(Vector2 value) { }

	private static void set_anchorMin_Injected(nint _unity_self, in Vector2 value) { }

	public void set_offsetMax(Vector2 value) { }

	public void set_offsetMin(Vector2 value) { }

	public void set_pivot(Vector2 value) { }

	private static void set_pivot_Injected(nint _unity_self, in Vector2 value) { }

	public void set_sendChildDimensionsChange(bool value) { }

	private static void set_sendChildDimensionsChange_Injected(nint _unity_self, bool value) { }

	public void set_sizeDelta(Vector2 value) { }

	private static void set_sizeDelta_Injected(nint _unity_self, in Vector2 value) { }

	public void SetSizeWithCurrentAnchors(Axis axis, float size) { }

}

