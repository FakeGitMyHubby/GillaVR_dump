namespace UnityEngine.UIElements;

internal struct PanelInputSettings
{
	private struct FocusableHierarchyTraversal
	{
		public VisualElement root; //Field offset: 0x0
		public VisualElement currentFocusable; //Field offset: 0x8
		public Rect validRect; //Field offset: 0x10
		public bool firstPass; //Field offset: 0x20
		public ChangeDirection direction; //Field offset: 0x28

		public VisualElement GetBestOverall(VisualElement candidate, VisualElement bestSoFar = null) { }

		private int Order(VisualElement a, VisualElement b) { }

		private int StrictOrder(VisualElement a, VisualElement b) { }

		private int StrictOrder(Rect ra, Rect rb) { }

		private int TieBreaker(Rect ra, Rect rb) { }

		private bool ValidateElement(VisualElement v) { }

		private bool ValidateHierarchyTraversal(VisualElement v) { }

	}

	private static PanelInputSettings s_Default; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Determines whether world space panels process input events. Disable this if you need UGUI support but do not require world space input to improve performance.")]
	internal bool m_ProcessWorldSpaceInput; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Determines which layers can block input events on world space panels.")]
	internal LayerMask m_InteractionLayers; //Field offset: 0x4
	[SerializeField]
	[Tooltip("Sets how far away interactions with world-space UI are possible. Defaults to unlimited (infinity), but you can customize it for XR or performance needs. The distance uses GameObject units, consistent with transform positions and Camera clipping planes.")]
	internal float m_MaxInteractionDistance; //Field offset: 0x8
	[SerializeField]
	[Tooltip("Defines whether the Main Camera is used as the Event Camera for world space panels. Disable to specify alternative Event Camera(s) for raycasting input.")]
	internal bool m_DefaultEventCameraIsMainCamera; //Field offset: 0xC
	[SerializeField]
	[Tooltip("Defines the Event Camera(s) used for world space raycasting input.")]
	internal Camera[] m_EventCameras; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Determines which input event system is used for UI interactions when combining UI Toolkit and UGUI.")]
	internal InputRedirection m_PanelInputRedirection; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Automatically adds UI Toolkit components under the EventSystem to handle input redirection between UI Toolkit and UGUI panels. Disable to manually assign these components through code.")]
	internal bool m_AutoCreatePanelComponents; //Field offset: 0x1C

	public bool autoCreatePanelComponents
	{
		 get { } //Length: 8
	}

	public static PanelInputSettings Default
	{
		 get { } //Length: 96
	}

	public bool defaultEventCameraIsMainCamera
	{
		 get { } //Length: 8
	}

	public Camera[] eventCameras
	{
		 get { } //Length: 8
	}

	public LayerMask interactionLayers
	{
		 get { } //Length: 8
	}

	public float maxInteractionDistance
	{
		 get { } //Length: 8
	}

	public bool processWorldSpaceInput
	{
		 get { } //Length: 8
	}

	internal bool shouldRedirectInput
	{
		 get { } //Length: 16
	}

	private static PanelInputSettings() { }

	public bool get_autoCreatePanelComponents() { }

	public static PanelInputSettings get_Default() { }

	public bool get_defaultEventCameraIsMainCamera() { }

	public Camera[] get_eventCameras() { }

	public LayerMask get_interactionLayers() { }

	public float get_maxInteractionDistance() { }

	public bool get_processWorldSpaceInput() { }

	internal bool get_shouldRedirectInput() { }

}

