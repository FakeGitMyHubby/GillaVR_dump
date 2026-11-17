namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/LineRenderer.h")]
public sealed class LineRenderer : Renderer
{

	public Color endColor
	{
		 set { } //Length: 144
	}

	public float endWidth
	{
		 set { } //Length: 136
	}

	public int numCapVertices
	{
		 set { } //Length: 128
	}

	public int numCornerVertices
	{
		 set { } //Length: 128
	}

	[NativeProperty("PositionsCount")]
	public int positionCount
	{
		 set { } //Length: 128
	}

	public Color startColor
	{
		 set { } //Length: 144
	}

	public float startWidth
	{
		 set { } //Length: 136
	}

	public bool useWorldSpace
	{
		 set { } //Length: 128
	}

	public float widthMultiplier
	{
		 set { } //Length: 136
	}

	public LineRenderer() { }

	public void set_endColor(Color value) { }

	private static void set_endColor_Injected(nint _unity_self, in Color value) { }

	public void set_endWidth(float value) { }

	private static void set_endWidth_Injected(nint _unity_self, float value) { }

	public void set_numCapVertices(int value) { }

	private static void set_numCapVertices_Injected(nint _unity_self, int value) { }

	public void set_numCornerVertices(int value) { }

	private static void set_numCornerVertices_Injected(nint _unity_self, int value) { }

	public void set_positionCount(int value) { }

	private static void set_positionCount_Injected(nint _unity_self, int value) { }

	public void set_startColor(Color value) { }

	private static void set_startColor_Injected(nint _unity_self, in Color value) { }

	public void set_startWidth(float value) { }

	private static void set_startWidth_Injected(nint _unity_self, float value) { }

	public void set_useWorldSpace(bool value) { }

	private static void set_useWorldSpace_Injected(nint _unity_self, bool value) { }

	public void set_widthMultiplier(float value) { }

	private static void set_widthMultiplier_Injected(nint _unity_self, float value) { }

	public void SetPosition(int index, Vector3 position) { }

	private static void SetPosition_Injected(nint _unity_self, int index, in Vector3 position) { }

	[FreeFunction(Name = "LineRendererScripting::SetPositions", HasExplicitThis = True)]
	public void SetPositions(Vector3[] positions) { }

	private static void SetPositions_Injected(nint _unity_self, ref ManagedSpanWrapper positions) { }

}

