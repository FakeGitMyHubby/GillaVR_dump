namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule", "UnityEditor.VectorGraphicsModule"})]
internal abstract class BaseRuntimePanel : Panel
{
	[CompilerGenerated]
	private static class <>O
	{
		public static LayoutMeasureFunction <0>__Measure; //Field offset: 0x0

	}

	private static int s_CurrentRuntimePanelCounter; //Field offset: 0x0
	internal static readonly Func<Vector2, Vector3> DefaultScreenToPanelSpace; //Field offset: 0x8
	private GameObject m_SelectableGameObject; //Field offset: 0x1D0
	internal readonly int m_RuntimePanelCreationIndex; //Field offset: 0x1D8
	private float m_SortingPriority; //Field offset: 0x1DC
	internal int resolvedSortingIndex; //Field offset: 0x1E0
	[CompilerGenerated]
	private Action destroyed; //Field offset: 0x1E8
	[CompilerGenerated]
	private Action drawsInCamerasChanged; //Field offset: 0x1F0
	private float m_PixelsPerUnit; //Field offset: 0x1F8
	internal RenderTexture targetTexture; //Field offset: 0x200
	[CompilerGenerated]
	private int <targetDisplay>k__BackingField; //Field offset: 0x208
	private Func<Vector2, Vector3> m_ScreenToPanelSpace; //Field offset: 0x210

	public event Action destroyed
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	internal event Action drawsInCamerasChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	internal float pixelsPerUnit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int screenRenderingHeight
	{
		 get { } //Length: 88
	}

	internal int screenRenderingWidth
	{
		 get { } //Length: 88
	}

	public Func<Vector2, Vector3> screenToPanelSpace
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public GameObject selectableGameObject
	{
		 get { } //Length: 8
		 set { } //Length: 168
	}

	public float sortingPriority
	{
		 get { } //Length: 8
		 set { } //Length: 244
	}

	internal int targetDisplay
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static BaseRuntimePanel() { }

	protected BaseRuntimePanel(ScriptableObject ownerObject, EventDispatcher dispatcher = null) { }

	[CompilerGenerated]
	public void add_destroyed(Action value) { }

	[CompilerGenerated]
	internal void add_drawsInCamerasChanged(Action value) { }

	private void AssignPanelToComponents(BaseRuntimePanel panel) { }

	protected override void Dispose(bool disposing) { }

	internal float get_pixelsPerUnit() { }

	internal int get_screenRenderingHeight() { }

	internal int get_screenRenderingWidth() { }

	public Func<Vector2, Vector3> get_screenToPanelSpace() { }

	public GameObject get_selectableGameObject() { }

	public float get_sortingPriority() { }

	[CompilerGenerated]
	internal int get_targetDisplay() { }

	internal static int getScreenRenderingHeight(int display) { }

	internal static int getScreenRenderingWidth(int display) { }

	private void InvokeDrawsInCamerasChanged() { }

	internal void PointerEntersPanel(int pointerId, Vector3 position) { }

	internal void PointerLeavesPanel(int pointerId) { }

	[CompilerGenerated]
	public void remove_destroyed(Action value) { }

	[CompilerGenerated]
	internal void remove_drawsInCamerasChanged(Action value) { }

	public override void Render() { }

	internal Vector3 ScreenToPanel(Vector2 screen) { }

	internal bool ScreenToPanel(Vector2 screenPosition, Vector2 screenDelta, out Vector3 panelPosition, bool allowOutside = null) { }

	internal void set_pixelsPerUnit(float value) { }

	public void set_screenToPanelSpace(Func<Vector2, Vector3> value) { }

	public void set_selectableGameObject(GameObject value) { }

	public void set_sortingPriority(float value) { }

	[CompilerGenerated]
	internal void set_targetDisplay(int value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal void SetDrawsInCameras(bool value) { }

	internal virtual void Update() { }

}

