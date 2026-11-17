namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIRMeshBuilder.bindings.h")]
internal static class MeshBuilderNative
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass163_0
	{
		public UIAnimationBinder binder; //Field offset: 0x10

		public <>c__DisplayClass163_0() { }

		internal void <ConnectToAnimationBinder>b__0(PanelRenderer pr, VisualElement root, int version) { }

	}

	public struct NativeBorderParams
	{
		public Rect rect; //Field offset: 0x0
		public Color leftColor; //Field offset: 0x10
		public Color topColor; //Field offset: 0x20
		public Color rightColor; //Field offset: 0x30
		public Color bottomColor; //Field offset: 0x40
		public float leftWidth; //Field offset: 0x50
		public float topWidth; //Field offset: 0x54
		public float rightWidth; //Field offset: 0x58
		public float bottomWidth; //Field offset: 0x5C
		public Vector2 topLeftRadius; //Field offset: 0x60
		public Vector2 topRightRadius; //Field offset: 0x68
		public Vector2 bottomRightRadius; //Field offset: 0x70
		public Vector2 bottomLeftRadius; //Field offset: 0x78
		internal NativeColorPage leftColorPage; //Field offset: 0x80
		internal NativeColorPage topColorPage; //Field offset: 0x88
		internal NativeColorPage rightColorPage; //Field offset: 0x90
		internal NativeColorPage bottomColorPage; //Field offset: 0x98

	}

	public struct NativeColorPage
	{
		public int isValid; //Field offset: 0x0
		public Color32 pageAndID; //Field offset: 0x4

	}


	[NativeMethod(IsThreadSafe = True)]
	public static MeshWriteDataInterface MakeBorder(ref NativeBorderParams borderParams) { }

	private static void MakeBorder_Injected(ref NativeBorderParams borderParams, out MeshWriteDataInterface ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static MeshWriteDataInterface MakeSolidRect(ref NativeRectParams rectParams) { }

	private static void MakeSolidRect_Injected(ref NativeRectParams rectParams, out MeshWriteDataInterface ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static MeshWriteDataInterface MakeTexturedRect(ref NativeRectParams rectParams) { }

	private static void MakeTexturedRect_Injected(ref NativeRectParams rectParams, out MeshWriteDataInterface ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static MeshWriteDataInterface MakeVectorGraphics9SliceBackground(Vertex[] svgVertices, ushort[] svgIndices, float svgWidth, float svgHeight, Rect targetRect, Vector4 sliceLTRB, Color tint, NativeColorPage colorPage) { }

	private static void MakeVectorGraphics9SliceBackground_Injected(ref ManagedSpanWrapper svgVertices, ref ManagedSpanWrapper svgIndices, float svgWidth, float svgHeight, in Rect targetRect, in Vector4 sliceLTRB, in Color tint, in NativeColorPage colorPage, out MeshWriteDataInterface ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static MeshWriteDataInterface MakeVectorGraphicsStretchBackground(Vertex[] svgVertices, ushort[] svgIndices, float svgWidth, float svgHeight, Rect targetRect, Rect sourceUV, ScaleMode scaleMode, Color tint, NativeColorPage colorPage) { }

	private static void MakeVectorGraphicsStretchBackground_Injected(ref ManagedSpanWrapper svgVertices, ref ManagedSpanWrapper svgIndices, float svgWidth, float svgHeight, in Rect targetRect, in Rect sourceUV, ScaleMode scaleMode, in Color tint, in NativeColorPage colorPage, out MeshWriteDataInterface ret) { }

}

