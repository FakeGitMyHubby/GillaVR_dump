namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Panel Renderer (UI Toolkit)")]
[ExtensionOfNativeClass]
[HelpURL("ui-systems/panel-renderer-component")]
[NativeHeader("Modules/UIElements/Core/Native/Renderer/PanelRenderer.h")]
public sealed class PanelRenderer : Renderer, T
{
	[CompilerGenerated]
	private struct <>c__DisplayClass4_0
	{
		public KeyDownEvent evt; //Field offset: 0x0

	}

	public delegate UIReloadCallback
	{

		public UIReloadCallback(object object, nint method) { }

		public virtual void Invoke(PanelRenderer panelRenderer, VisualElement rootElement) { }

	}

	public delegate VersionedUIReloadCallback
	{

		public VersionedUIReloadCallback(object object, nint method) { }

		public virtual void Invoke(PanelRenderer panelRenderer, VisualElement rootElement, int version) { }

	}

	private static int s_CurrentPanelRendererCounter; //Field offset: 0x0
	internal static bool shouldCheckForRequiredReinsertions; //Field offset: 0x4
	private PanelRendererRootElement m_RootVisualElement; //Field offset: 0x18
	private VisualElementReferenceProvider m_ReferenceProvider; //Field offset: 0x20
	private UIReloadCallback m_OnUIReloadCallback; //Field offset: 0x28
	private VersionedUIReloadCallback m_OnVersionedUIReloadCallback; //Field offset: 0x30
	private int m_UIVersion; //Field offset: 0x38
	private bool m_UIReloadCallbackPending; //Field offset: 0x3C
	private bool m_RequiresReinsertion; //Field offset: 0x3D
	private bool m_IsAssetDirty; //Field offset: 0x3E
	[CompilerGenerated]
	private PanelSettings <previousPanelSettings>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private VisualTreeAsset <previousVisualTreeAsset>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <previousEnabled>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private int <previousSortingOrder>k__BackingField; //Field offset: 0x54
	private int m_SoftPointerCaptures; //Field offset: 0x58
	[CompilerGenerated]
	private VisualElementFocusRing <UnityEngine.UIElements.IPanelComponent.focusRing>k__BackingField; //Field offset: 0x60
	private int m_FirstChildInsertIndex; //Field offset: 0x68
	private int m_PanelRendererCreationIndex; //Field offset: 0x6C
	private BoxCollider m_WorldSpaceCollider; //Field offset: 0x70
	internal List<CommandList>[] commandLists; //Field offset: 0x78
	private PanelComponentList m_ChildrenContent; //Field offset: 0x80
	private bool m_RootHasWorldTransform; //Field offset: 0x88

	internal RuntimePanel containerPanel
	{
		 get { } //Length: 132
	}

	internal int firstChildInsertIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool isAssetDirty
	{
		 set { } //Length: 140
	}

	private bool isWorldSpace
	{
		 get { } //Length: 152
	}

	private ScriptableObject nativePanelSettings
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	private PanelRenderer nativeParentUI
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	private int nativePivot
	{
		 get { } //Length: 120
	}

	private int nativePivotReferenceSize
	{
		 get { } //Length: 120
	}

	private int nativePosition
	{
		 get { } //Length: 120
	}

	private ScriptableObject nativeVisualTreeAsset
	{
		 get { } //Length: 148
	}

	private float nativeWorldSpaceSizeHeight
	{
		 get { } //Length: 120
	}

	private int nativeWorldSpaceSizeMode
	{
		 get { } //Length: 120
	}

	private float nativeWorldSpaceSizeWidth
	{
		 get { } //Length: 120
	}

	public PanelSettings panelSettings
	{
		 get { } //Length: 284
		 set { } //Length: 236
	}

	public PanelRenderer parentUI
	{
		 get { } //Length: 4
		private set { } //Length: 4
	}

	public Pivot pivot
	{
		 get { } //Length: 4
	}

	public PivotReferenceSize pivotReferenceSize
	{
		 get { } //Length: 4
	}

	internal float pixelsPerUnit
	{
		 get { } //Length: 32
	}

	public Position position
	{
		 get { } //Length: 4
	}

	internal bool previousEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal PanelSettings previousPanelSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal int previousSortingOrder
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal VisualTreeAsset previousVisualTreeAsset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal VisualElementReferenceProvider referenceProvider
	{
		 get { } //Length: 112
	}

	internal bool requiresReinsertion
	{
		 get { } //Length: 8
		 set { } //Length: 176
	}

	internal PanelRendererRootElement rootVisualElement
	{
		 get { } //Length: 8
		 set { } //Length: 8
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
		 get { } //Length: 4
	}

	private int UnityEngine.UIElements.IPanelComponent.softPointerCaptures
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private float UnityEngine.UIElements.IPanelComponent.sortingOrder
	{
		 get { } //Length: 24
	}

	public VisualTreeAsset visualTreeAsset
	{
		 get { } //Length: 128
	}

	public Vector2 worldSpaceSize
	{
		 get { } //Length: 48
	}

	public WorldSpaceSizeMode worldSpaceSizeMode
	{
		 get { } //Length: 4
	}

	private void AddChildAndInsertContentToVisualTree(PanelRenderer child) { }

	internal void AddDrawCallData(int safeFrameIndex, Material mat, uint textureSlotCount, uint forceRenderType, nint serializedCommandsPtr, int commandCount, CommandListState state) { }

	private static void AddDrawCallData_Injected(nint _unity_self, int safeFrameIndex, nint mat, uint textureSlotCount, uint forceRenderType, nint serializedCommandsPtr, int commandCount, in CommandListState state) { }

	internal void AddRootVisualElementToTree() { }

	private void ClearTransform() { }

	[RequiredByNativeCode(Optional = True)]
	internal void ConnectToAnimationBinder() { }

	private PanelRenderer FindParentPanelRenderer() { }

	internal RuntimePanel get_containerPanel() { }

	internal int get_firstChildInsertIndex() { }

	private bool get_isWorldSpace() { }

	private ScriptableObject get_nativePanelSettings() { }

	private static nint get_nativePanelSettings_Injected(nint _unity_self) { }

	private PanelRenderer get_nativeParentUI() { }

	private static nint get_nativeParentUI_Injected(nint _unity_self) { }

	private int get_nativePivot() { }

	private static int get_nativePivot_Injected(nint _unity_self) { }

	private int get_nativePivotReferenceSize() { }

	private static int get_nativePivotReferenceSize_Injected(nint _unity_self) { }

	private int get_nativePosition() { }

	private static int get_nativePosition_Injected(nint _unity_self) { }

	private ScriptableObject get_nativeVisualTreeAsset() { }

	private static nint get_nativeVisualTreeAsset_Injected(nint _unity_self) { }

	private float get_nativeWorldSpaceSizeHeight() { }

	private static float get_nativeWorldSpaceSizeHeight_Injected(nint _unity_self) { }

	private int get_nativeWorldSpaceSizeMode() { }

	private static int get_nativeWorldSpaceSizeMode_Injected(nint _unity_self) { }

	private float get_nativeWorldSpaceSizeWidth() { }

	private static float get_nativeWorldSpaceSizeWidth_Injected(nint _unity_self) { }

	public PanelSettings get_panelSettings() { }

	public PanelRenderer get_parentUI() { }

	public Pivot get_pivot() { }

	public PivotReferenceSize get_pivotReferenceSize() { }

	internal float get_pixelsPerUnit() { }

	public Position get_position() { }

	[CompilerGenerated]
	internal bool get_previousEnabled() { }

	[CompilerGenerated]
	internal PanelSettings get_previousPanelSettings() { }

	[CompilerGenerated]
	internal int get_previousSortingOrder() { }

	[CompilerGenerated]
	internal VisualTreeAsset get_previousVisualTreeAsset() { }

	internal VisualElementReferenceProvider get_referenceProvider() { }

	internal bool get_requiresReinsertion() { }

	internal PanelRendererRootElement get_rootVisualElement() { }

	public VisualTreeAsset get_visualTreeAsset() { }

	public Vector2 get_worldSpaceSize() { }

	public WorldSpaceSizeMode get_worldSpaceSizeMode() { }

	internal UIAnimationBinder GetAnimationBinder() { }

	private static nint GetAnimationBinder_Injected(nint _unity_self) { }

	private void InitRootVisualElement(bool visualTreeAssetChanged = null) { }

	private void InvokeUIReloadCallbacks() { }

	private bool IsActiveAndEnabled() { }

	[RequiredByNativeCode(Optional = True)]
	private void OnPanelRendererAwake() { }

	[RequiredByNativeCode(Optional = True)]
	private void OnPanelRendererCheckConsistency() { }

	[RequiredByNativeCode(Optional = True)]
	private void OnPanelRendererCleanup() { }

	[RequiredByNativeCode(Optional = True)]
	private void OnPanelRendererDeactivated() { }

	internal Vector2 PivotOffset() { }

	internal void ReactToHierarchyChanges() { }

	internal void RefreshAssets() { }

	public void RegisterUIReloadCallback(VersionedUIReloadCallback callback) { }

	private void RemoveChild(PanelRenderer child) { }

	internal void RemoveFromHierarchy() { }

	internal void RemoveWorldSpaceCollider() { }

	internal void ResetAllDrawCallData() { }

	private static void ResetAllDrawCallData_Injected(nint _unity_self) { }

	internal void ResetDrawCallData(int safeFrameIndex) { }

	private static void ResetDrawCallData_Injected(nint _unity_self, int safeFrameIndex) { }

	internal void set_firstChildInsertIndex(int value) { }

	internal void set_isAssetDirty(bool value) { }

	private void set_nativePanelSettings(ScriptableObject value) { }

	private static void set_nativePanelSettings_Injected(nint _unity_self, nint value) { }

	private void set_nativeParentUI(PanelRenderer value) { }

	private static void set_nativeParentUI_Injected(nint _unity_self, nint value) { }

	public void set_panelSettings(PanelSettings value) { }

	private void set_parentUI(PanelRenderer value) { }

	[CompilerGenerated]
	internal void set_previousEnabled(bool value) { }

	[CompilerGenerated]
	internal void set_previousPanelSettings(PanelSettings value) { }

	[CompilerGenerated]
	internal void set_previousSortingOrder(int value) { }

	[CompilerGenerated]
	internal void set_previousVisualTreeAsset(VisualTreeAsset value) { }

	internal void set_requiresReinsertion(bool value) { }

	internal void set_rootVisualElement(PanelRendererRootElement value) { }

	private void SetAllDirty() { }

	private void SetTransform() { }

	internal void SetupFromHierarchy() { }

	internal void SetupPosition() { }

	internal void SetupRootClassList() { }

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

	private void UpdateLocalBounds() { }

	internal void UpdateWorldSpaceCollider(ColliderUpdateMode mode) { }

}

