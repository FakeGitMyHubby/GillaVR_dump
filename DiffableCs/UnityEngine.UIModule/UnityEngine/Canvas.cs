namespace UnityEngine;

public sealed class Canvas : Behaviour
{
	private static WillRenderCanvases preWillRenderCanvases; //Field offset: 0x0
	private static WillRenderCanvases willRenderCanvases; //Field offset: 0x8
	private static Action<int> <externBeginRenderOverlays>k__BackingField; //Field offset: 0x10
	private static Action<int, int> <externRenderOverlaysBefore>k__BackingField; //Field offset: 0x18
	private static Action<int> <externEndRenderOverlays>k__BackingField; //Field offset: 0x20

	public static event WillRenderCanvases preWillRenderCanvases
	{
		 add { } //Length: 184
		 remove { } //Length: 184
	}

	public static event WillRenderCanvases willRenderCanvases
	{
		 add { } //Length: 188
		 remove { } //Length: 188
	}

	public AdditionalCanvasShaderChannels additionalShaderChannels
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	internal static Action<int> externBeginRenderOverlays
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	internal static Action<int> externEndRenderOverlays
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	internal static Action<int, int> externRenderOverlaysBefore
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	public bool isRootCanvas
	{
		 get { } //Length: 120
	}

	public bool overrideSorting
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool pixelPerfect
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public Rect pixelRect
	{
		 get { } //Length: 148
	}

	public float referencePixelsPerUnit
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public Vector2 renderingDisplaySize
	{
		 get { } //Length: 136
	}

	public RenderMode renderMode
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int renderOrder
	{
		 get { } //Length: 120
	}

	public Canvas rootCanvas
	{
		 get { } //Length: 148
	}

	public float scaleFactor
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public int sortingLayerID
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int sortingOrder
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int targetDisplay
	{
		 get { } //Length: 120
	}

	public bool vertexColorAlwaysGammaSpace
	{
		 set { } //Length: 128
	}

	public Camera worldCamera
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	public Canvas() { }

	public static void add_preWillRenderCanvases(WillRenderCanvases value) { }

	public static void add_willRenderCanvases(WillRenderCanvases value) { }

	private static void BeginRenderExtraOverlays(int displayIndex) { }

	private static void EndRenderExtraOverlays(int displayIndex) { }

	public static void ForceUpdateCanvases() { }

	public AdditionalCanvasShaderChannels get_additionalShaderChannels() { }

	private static AdditionalCanvasShaderChannels get_additionalShaderChannels_Injected(nint _unity_self) { }

	internal static Action<int> get_externBeginRenderOverlays() { }

	internal static Action<int> get_externEndRenderOverlays() { }

	internal static Action<int, int> get_externRenderOverlaysBefore() { }

	public bool get_isRootCanvas() { }

	private static bool get_isRootCanvas_Injected(nint _unity_self) { }

	public bool get_overrideSorting() { }

	private static bool get_overrideSorting_Injected(nint _unity_self) { }

	public bool get_pixelPerfect() { }

	private static bool get_pixelPerfect_Injected(nint _unity_self) { }

	public Rect get_pixelRect() { }

	private static void get_pixelRect_Injected(nint _unity_self, out Rect ret) { }

	public float get_referencePixelsPerUnit() { }

	private static float get_referencePixelsPerUnit_Injected(nint _unity_self) { }

	public Vector2 get_renderingDisplaySize() { }

	private static void get_renderingDisplaySize_Injected(nint _unity_self, out Vector2 ret) { }

	public RenderMode get_renderMode() { }

	private static RenderMode get_renderMode_Injected(nint _unity_self) { }

	public int get_renderOrder() { }

	private static int get_renderOrder_Injected(nint _unity_self) { }

	public Canvas get_rootCanvas() { }

	private static nint get_rootCanvas_Injected(nint _unity_self) { }

	public float get_scaleFactor() { }

	private static float get_scaleFactor_Injected(nint _unity_self) { }

	public int get_sortingLayerID() { }

	private static int get_sortingLayerID_Injected(nint _unity_self) { }

	public int get_sortingOrder() { }

	private static int get_sortingOrder_Injected(nint _unity_self) { }

	public int get_targetDisplay() { }

	private static int get_targetDisplay_Injected(nint _unity_self) { }

	public Camera get_worldCamera() { }

	private static nint get_worldCamera_Injected(nint _unity_self) { }

	public static Material GetDefaultCanvasMaterial() { }

	private static nint GetDefaultCanvasMaterial_Injected() { }

	public static Material GetETC1SupportedCanvasMaterial() { }

	private static nint GetETC1SupportedCanvasMaterial_Injected() { }

	public static void remove_preWillRenderCanvases(WillRenderCanvases value) { }

	public static void remove_willRenderCanvases(WillRenderCanvases value) { }

	private static void RenderExtraOverlaysBefore(int displayIndex, int sortingOrder) { }

	private static void SendPreWillRenderCanvases() { }

	private static void SendWillRenderCanvases() { }

	public void set_additionalShaderChannels(AdditionalCanvasShaderChannels value) { }

	private static void set_additionalShaderChannels_Injected(nint _unity_self, AdditionalCanvasShaderChannels value) { }

	internal static void set_externBeginRenderOverlays(Action<int> value) { }

	internal static void set_externEndRenderOverlays(Action<int> value) { }

	internal static void set_externRenderOverlaysBefore(Action<int, int> value) { }

	public void set_overrideSorting(bool value) { }

	private static void set_overrideSorting_Injected(nint _unity_self, bool value) { }

	public void set_pixelPerfect(bool value) { }

	private static void set_pixelPerfect_Injected(nint _unity_self, bool value) { }

	public void set_referencePixelsPerUnit(float value) { }

	private static void set_referencePixelsPerUnit_Injected(nint _unity_self, float value) { }

	public void set_renderMode(RenderMode value) { }

	private static void set_renderMode_Injected(nint _unity_self, RenderMode value) { }

	public void set_scaleFactor(float value) { }

	private static void set_scaleFactor_Injected(nint _unity_self, float value) { }

	public void set_sortingLayerID(int value) { }

	private static void set_sortingLayerID_Injected(nint _unity_self, int value) { }

	public void set_sortingOrder(int value) { }

	private static void set_sortingOrder_Injected(nint _unity_self, int value) { }

	public void set_vertexColorAlwaysGammaSpace(bool value) { }

	private static void set_vertexColorAlwaysGammaSpace_Injected(nint _unity_self, bool value) { }

	public void set_worldCamera(Camera value) { }

	private static void set_worldCamera_Injected(nint _unity_self, nint value) { }

	internal static void SetExternalCanvasEnabled(bool enabled) { }

}

