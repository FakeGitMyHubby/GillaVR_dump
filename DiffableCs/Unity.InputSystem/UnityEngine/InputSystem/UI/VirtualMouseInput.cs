namespace UnityEngine.InputSystem.UI;

public class VirtualMouseInput : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<RaycastHitData> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortedRaycastGraphics>b__25_0(RaycastHitData g1, RaycastHitData g2) { }

	}

	private CursorMode m_CursorMode; //Field offset: 0x20
	private Graphic m_CursorGraphic; //Field offset: 0x28
	private RectTransform m_CursorTransform; //Field offset: 0x30
	private float m_CursorSpeed; //Field offset: 0x38
	private float m_ScrollSpeed; //Field offset: 0x3C
	private InputActionProperty m_StickAction; //Field offset: 0x40
	private InputActionProperty m_LeftButtonAction; //Field offset: 0x58
	private InputActionProperty m_MiddleButtonAction; //Field offset: 0x70
	private InputActionProperty m_RightButtonAction; //Field offset: 0x88
	private InputActionProperty m_ForwardButtonAction; //Field offset: 0xA0
	private InputActionProperty m_BackButtonAction; //Field offset: 0xB8
	private InputActionProperty m_ScrollWheelAction; //Field offset: 0xD0
	private Canvas m_Canvas; //Field offset: 0xE8
	private CanvasScaler m_CanvasScaler; //Field offset: 0xF0
	private Mouse m_VirtualMouse; //Field offset: 0xF8
	private Mouse m_SystemMouse; //Field offset: 0x100
	private Action m_AfterInputUpdateDelegate; //Field offset: 0x108
	private Action<CallbackContext> m_ButtonActionTriggeredDelegate; //Field offset: 0x110
	private double m_LastTime; //Field offset: 0x118
	private Vector2 m_LastStickValue; //Field offset: 0x120

	public InputActionProperty backButtonAction
	{
		 get { } //Length: 20
		 set { } //Length: 140
	}

	public Graphic cursorGraphic
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public CursorMode cursorMode
	{
		 get { } //Length: 8
		 set { } //Length: 260
	}

	public float cursorSpeed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RectTransform cursorTransform
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public InputActionProperty forwardButtonAction
	{
		 get { } //Length: 20
		 set { } //Length: 140
	}

	public InputActionProperty leftButtonAction
	{
		 get { } //Length: 20
		 set { } //Length: 140
	}

	public InputActionProperty middleButtonAction
	{
		 get { } //Length: 20
		 set { } //Length: 140
	}

	public InputActionProperty rightButtonAction
	{
		 get { } //Length: 20
		 set { } //Length: 140
	}

	public float scrollSpeed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public InputActionProperty scrollWheelAction
	{
		 get { } //Length: 20
		 set { } //Length: 48
	}

	public InputActionProperty stickAction
	{
		 get { } //Length: 20
		 set { } //Length: 48
	}

	public Mouse virtualMouse
	{
		 get { } //Length: 8
	}

	public VirtualMouseInput() { }

	public InputActionProperty get_backButtonAction() { }

	public Graphic get_cursorGraphic() { }

	public CursorMode get_cursorMode() { }

	public float get_cursorSpeed() { }

	public RectTransform get_cursorTransform() { }

	public InputActionProperty get_forwardButtonAction() { }

	public InputActionProperty get_leftButtonAction() { }

	public InputActionProperty get_middleButtonAction() { }

	public InputActionProperty get_rightButtonAction() { }

	public float get_scrollSpeed() { }

	public InputActionProperty get_scrollWheelAction() { }

	public InputActionProperty get_stickAction() { }

	public Mouse get_virtualMouse() { }

	private void OnAfterInputUpdate() { }

	private void OnButtonActionTriggered(CallbackContext context) { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public void set_backButtonAction(InputActionProperty value) { }

	public void set_cursorGraphic(Graphic value) { }

	public void set_cursorMode(CursorMode value) { }

	public void set_cursorSpeed(float value) { }

	public void set_cursorTransform(RectTransform value) { }

	public void set_forwardButtonAction(InputActionProperty value) { }

	public void set_leftButtonAction(InputActionProperty value) { }

	public void set_middleButtonAction(InputActionProperty value) { }

	public void set_rightButtonAction(InputActionProperty value) { }

	public void set_scrollSpeed(float value) { }

	public void set_scrollWheelAction(InputActionProperty value) { }

	public void set_stickAction(InputActionProperty value) { }

	private static void SetAction(ref InputActionProperty field, InputActionProperty value) { }

	private static void SetActionCallback(InputActionProperty field, Action<CallbackContext> callback, bool install = null) { }

	private void TryEnableHardwareCursor() { }

	private void TryFindCanvas() { }

	private void UpdateMotion() { }

}

