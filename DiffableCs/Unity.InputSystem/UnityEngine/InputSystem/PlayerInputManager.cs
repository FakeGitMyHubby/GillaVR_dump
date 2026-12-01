namespace UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
	public class ControlsChangedEvent
	{

		public ControlsChangedEvent() { }

	}

	public class PlayerJoinedEvent
	{

		public PlayerJoinedEvent() { }

	}

	public const string PlayerJoinedMessage = null; //Field offset: 0x0
	public const string PlayerLeftMessage = null; //Field offset: 0x0
	private static PlayerInputManager <instance>k__BackingField; //Field offset: 0x0
	internal PlayerNotifications m_NotificationBehavior; //Field offset: 0x20
	internal int m_MaxPlayerCount; //Field offset: 0x24
	internal bool m_AllowJoining; //Field offset: 0x28
	internal PlayerJoinBehavior m_JoinBehavior; //Field offset: 0x2C
	internal PlayerJoinedEvent m_PlayerJoinedEvent; //Field offset: 0x30
	internal PlayerLeftEvent m_PlayerLeftEvent; //Field offset: 0x38
	internal InputActionProperty m_JoinAction; //Field offset: 0x40
	internal GameObject m_PlayerPrefab; //Field offset: 0x58
	internal bool m_SplitScreen; //Field offset: 0x60
	internal bool m_MaintainAspectRatioInSplitScreen; //Field offset: 0x61
	internal int m_FixedNumberOfSplitScreens; //Field offset: 0x64
	internal Rect m_SplitScreenRect; //Field offset: 0x68
	private bool m_JoinActionDelegateHooked; //Field offset: 0x78
	private bool m_UnpairedDeviceUsedDelegateHooked; //Field offset: 0x79
	private Action<CallbackContext> m_JoinActionDelegate; //Field offset: 0x80
	private Action<InputControl, InputEventPtr> m_UnpairedDeviceUsedDelegate; //Field offset: 0x88
	private CallbackArray<Action<PlayerInput>> m_PlayerJoinedCallbacks; //Field offset: 0x90
	private CallbackArray<Action<PlayerInput>> m_PlayerLeftCallbacks; //Field offset: 0xE0

	public event Action<PlayerInput> onPlayerJoined
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public event Action<PlayerInput> onPlayerLeft
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public int fixedNumberOfSplitScreens
	{
		 get { } //Length: 8
	}

	public static PlayerInputManager instance
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public InputActionProperty joinAction
	{
		 get { } //Length: 20
		 set { } //Length: 184
	}

	public PlayerJoinBehavior joinBehavior
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	public bool joiningEnabled
	{
		 get { } //Length: 8
	}

	public bool maintainAspectRatioInSplitScreen
	{
		 get { } //Length: 8
	}

	public int maxPlayerCount
	{
		 get { } //Length: 8
	}

	internal static string[] messages
	{
		 get { } //Length: 188
	}

	public PlayerNotifications notificationBehavior
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int playerCount
	{
		 get { } //Length: 88
	}

	public PlayerJoinedEvent playerJoinedEvent
	{
		 get { } //Length: 108
	}

	public PlayerLeftEvent playerLeftEvent
	{
		 get { } //Length: 108
	}

	public GameObject playerPrefab
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool splitScreen
	{
		 get { } //Length: 8
		 set { } //Length: 596
	}

	public Rect splitScreenArea
	{
		 get { } //Length: 12
	}

	public PlayerInputManager() { }

	public void add_onPlayerJoined(Action<PlayerInput> value) { }

	public void add_onPlayerLeft(Action<PlayerInput> value) { }

	private bool CheckIfPlayerCanJoin(int playerIndex = null) { }

	public void DisableJoining() { }

	public void EnableJoining() { }

	public int get_fixedNumberOfSplitScreens() { }

	public static PlayerInputManager get_instance() { }

	public InputActionProperty get_joinAction() { }

	public PlayerJoinBehavior get_joinBehavior() { }

	public bool get_joiningEnabled() { }

	public bool get_maintainAspectRatioInSplitScreen() { }

	public int get_maxPlayerCount() { }

	internal static string[] get_messages() { }

	public PlayerNotifications get_notificationBehavior() { }

	public int get_playerCount() { }

	public PlayerJoinedEvent get_playerJoinedEvent() { }

	public PlayerLeftEvent get_playerLeftEvent() { }

	public GameObject get_playerPrefab() { }

	public bool get_splitScreen() { }

	public Rect get_splitScreenArea() { }

	private bool IsDeviceUsableWithPlayerActions(InputDevice device) { }

	public PlayerInput JoinPlayer(int playerIndex = null, int splitScreenIndex = null, string controlScheme = null, InputDevice pairWithDevice = null) { }

	public PlayerInput JoinPlayer(int playerIndex = null, int splitScreenIndex = null, string controlScheme = null, InputDevice[] pairWithDevices) { }

	public void JoinPlayerFromAction(CallbackContext context) { }

	public void JoinPlayerFromActionIfNotAlreadyJoined(CallbackContext context) { }

	internal void JoinPlayerFromUI() { }

	internal void NotifyPlayerJoined(PlayerInput player) { }

	internal void NotifyPlayerLeft(PlayerInput player) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnUnpairedDeviceUsed(InputControl control, InputEventPtr eventPtr) { }

	public void remove_onPlayerJoined(Action<PlayerInput> value) { }

	public void remove_onPlayerLeft(Action<PlayerInput> value) { }

	private static void set_instance(PlayerInputManager value) { }

	public void set_joinAction(InputActionProperty value) { }

	public void set_joinBehavior(PlayerJoinBehavior value) { }

	public void set_notificationBehavior(PlayerNotifications value) { }

	public void set_playerPrefab(GameObject value) { }

	public void set_splitScreen(bool value) { }

	private void UpdateSplitScreen() { }

	private void ValidateInputActionAsset() { }

}

