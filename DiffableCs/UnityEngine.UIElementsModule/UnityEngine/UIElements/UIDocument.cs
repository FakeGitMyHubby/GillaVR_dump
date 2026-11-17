namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Legacy/UI Document (UI Toolkit)")]
[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
[ExecuteAlways]
[HelpURL("UIE-get-started-with-runtime-ui")]
public sealed class UIDocument : MonoBehaviour, T
{
	internal const string k_RootStyleClassName = null; //Field offset: 0x0
	internal const string k_VisualElementNameSuffix = null; //Field offset: 0x0
	internal const string k_EditorElementsWarningMessage = null; //Field offset: 0x0
	private const int k_DefaultSortingOrder = null; //Field offset: 0x0
	private static int s_CurrentUIDocumentCounter; //Field offset: 0x0
	internal static int EnabledDocumentCount; //Field offset: 0x4
	internal readonly int m_UIDocumentCreationIndex; //Field offset: 0x20
	[SerializeField]
	private PanelSettings m_PanelSettings; //Field offset: 0x28
	private PanelSettings m_PreviousPanelSettings; //Field offset: 0x30
	[SerializeField]
	private UIDocument m_ParentUI; //Field offset: 0x38
	private PanelComponentList m_ChildrenContent; //Field offset: 0x40
	private List<IPanelComponent> m_ChildrenContentCopy; //Field offset: 0x48
	[SerializeField]
	private VisualTreeAsset sourceAsset; //Field offset: 0x50
	private UIDocumentRootElement m_RootVisualElement; //Field offset: 0x58
	[CompilerGenerated]
	private VisualElementFocusRing <UnityEngine.UIElements.IPanelComponent.focusRing>k__BackingField; //Field offset: 0x60
	private int m_SoftPointerCaptures; //Field offset: 0x68
	private int m_FirstChildInsertIndex; //Field offset: 0x6C
	[SerializeField]
	private float m_SortingOrder; //Field offset: 0x70
	[SerializeField]
	private Position m_Position; //Field offset: 0x74
	[SerializeField]
	private WorldSpaceSizeMode m_WorldSpaceSizeMode; //Field offset: 0x78
	[SerializeField]
	private float m_WorldSpaceWidth; //Field offset: 0x7C
	[SerializeField]
	private float m_WorldSpaceHeight; //Field offset: 0x80
	[SerializeField]
	private PivotReferenceSize m_PivotReferenceSize; //Field offset: 0x84
	[SerializeField]
	private Pivot m_Pivot; //Field offset: 0x88
	[HideInInspector]
	[SerializeField]
	private BoxCollider m_WorldSpaceCollider; //Field offset: 0x90
	private bool m_RootHasWorldTransform; //Field offset: 0x98

	internal RuntimePanel containerPanel
	{
		 get { } //Length: 132
	}

	internal int firstChildInsertIndex
	{
		 get { } //Length: 8
	}

	private bool isWorldSpace
	{
		 get { } //Length: 136
	}

	public PanelSettings panelSettings
	{
		 get { } //Length: 8
		 set { } //Length: 924
	}

	public UIDocument parentUI
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Pivot pivot
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PivotReferenceSize pivotReferenceSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private float pixelsPerUnit
	{
		 get { } //Length: 32
	}

	public Position position
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public VisualElement rootVisualElement
	{
		 get { } //Length: 8
		private set { } //Length: 360
	}

	public IRuntimePanel runtimePanel
	{
		 get { } //Length: 4
	}

	public float sortingOrder
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	private int UnityEngine.UIElements.IPanelComponent.creationIndex
	{
		 get { } //Length: 8
	}

	private VisualElementFocusRing UnityEngine.UIElements.IPanelComponent.focusRing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private GameObject UnityEngine.UIElements.IPanelComponent.gameObject
	{
		 get { } //Length: 8
	}

	private IPanelComponent UnityEngine.UIElements.IPanelComponent.parentUI
	{
		 get { } //Length: 8
	}

	private int UnityEngine.UIElements.IPanelComponent.softPointerCaptures
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private float UnityEngine.UIElements.IPanelComponent.sortingOrder
	{
		 get { } //Length: 8
	}

	public VisualTreeAsset visualTreeAsset
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public Vector2 worldSpaceSize
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public WorldSpaceSizeMode worldSpaceSizeMode
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	private void _Enable() { }

	private UIDocument() { }

	internal void AddChildAndInsertContentToVisualTree(UIDocument child) { }

	private void AddOrRemoveRendererComponent() { }

	private void AddRootVisualElementToTree() { }

	internal void ApplySortingOrder() { }

	private void Awake() { }

	private void ClearTransform() { }

	private UIDocument FindUIDocumentParent() { }

	internal RuntimePanel get_containerPanel() { }

	internal int get_firstChildInsertIndex() { }

	private bool get_isWorldSpace() { }

	public PanelSettings get_panelSettings() { }

	public UIDocument get_parentUI() { }

	public Pivot get_pivot() { }

	public PivotReferenceSize get_pivotReferenceSize() { }

	private float get_pixelsPerUnit() { }

	public Position get_position() { }

	public VisualElement get_rootVisualElement() { }

	public IRuntimePanel get_runtimePanel() { }

	public float get_sortingOrder() { }

	public VisualTreeAsset get_visualTreeAsset() { }

	public Vector2 get_worldSpaceSize() { }

	public WorldSpaceSizeMode get_worldSpaceSizeMode() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnTransformChildrenChanged() { }

	private void OnTransformParentChanged() { }

	internal Vector2 PivotOffset() { }

	internal void ReactToHierarchyChanged() { }

	private void RecreateUI() { }

	private void RemoveChild(UIDocument child) { }

	private void RemoveFromHierarchy() { }

	internal void RemoveWorldSpaceCollider() { }

	internal void Reset() { }

	private Bounds SanitizeRendererBounds(Bounds b) { }

	public void set_panelSettings(PanelSettings value) { }

	private void set_parentUI(UIDocument value) { }

	public void set_pivot(Pivot value) { }

	public void set_pivotReferenceSize(PivotReferenceSize value) { }

	public void set_position(Position value) { }

	private void set_rootVisualElement(VisualElement value) { }

	public void set_sortingOrder(float value) { }

	public void set_visualTreeAsset(VisualTreeAsset value) { }

	public void set_worldSpaceSize(Vector2 value) { }

	public void set_worldSpaceSizeMode(WorldSpaceSizeMode value) { }

	private void SetTransform() { }

	private void SetupFromHierarchy() { }

	internal void SetupPosition() { }

	private void SetupRootClassList() { }

	private void SetupWorldSpaceSize() { }

	private int UnityEngine.UIElements.IPanelComponent.get_creationIndex() { }

	[CompilerGenerated]
	private VisualElementFocusRing UnityEngine.UIElements.IPanelComponent.get_focusRing() { }

	private GameObject UnityEngine.UIElements.IPanelComponent.get_gameObject() { }

	private IPanelComponent UnityEngine.UIElements.IPanelComponent.get_parentUI() { }

	private int UnityEngine.UIElements.IPanelComponent.get_softPointerCaptures() { }

	private float UnityEngine.UIElements.IPanelComponent.get_sortingOrder() { }

	private IRuntimePanel UnityEngine.UIElements.IPanelComponent.GetContainerPanel() { }

	private Vector3 UnityEngine.UIElements.IPanelComponent.GetPanelPosition(IEventHandler pickedElement, Ray worldRay) { }

	private IEventHandler UnityEngine.UIElements.IPanelComponent.GetRoot() { }

	private VisualElement UnityEngine.UIElements.IPanelComponent.GetRootVisualElement() { }

	private void UnityEngine.UIElements.IPanelComponent.PerformUpdate() { }

	private void UnityEngine.UIElements.IPanelComponent.PerformValidation(bool forced) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.IPanelComponent.set_focusRing(VisualElementFocusRing value) { }

	private void UnityEngine.UIElements.IPanelComponent.set_softPointerCaptures(int value) { }

	private void UnityEngine.UIElements.IPanelComponent.SetComponentEnabled(bool enabled) { }

	private void UpdateIsWorldSpaceRootFlag() { }

	private void UpdateRenderer() { }

	internal void UpdateWorldSpaceCollider(ColliderUpdateMode mode) { }

}

