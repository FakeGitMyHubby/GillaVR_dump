namespace UnityEngine.InputSystem.Utilities;

public sealed class InputActionTrace : IList<Destination>, T, IList<ExtensionDataMember>
{
	public struct ActionEventPtr
	{
		internal InputActionState m_State; //Field offset: 0x0
		internal ActionEvent* m_Ptr; //Field offset: 0x8

		public InputAction action
		{
			 get { } //Length: 36
		}

		public InputControl control
		{
			 get { } //Length: 64
		}

		public double duration
		{
			 get { } //Length: 48
		}

		public IInputInteraction interaction
		{
			 get { } //Length: 88
		}

		public InputActionPhase phase
		{
			 get { } //Length: 12
		}

		public double startTime
		{
			 get { } //Length: 12
		}

		public double time
		{
			 get { } //Length: 24
		}

		public int valueSizeInBytes
		{
			 get { } //Length: 12
		}

		public InputAction get_action() { }

		public InputControl get_control() { }

		public double get_duration() { }

		public IInputInteraction get_interaction() { }

		public InputActionPhase get_phase() { }

		public double get_startTime() { }

		public double get_time() { }

		public int get_valueSizeInBytes() { }

		public void ReadValue(void* buffer, int bufferSize) { }

		public T ReadValue() { }

		public object ReadValueAsObject() { }

		public override string ToString() { }

	}

	private enum TapPhase : int
	{
		None = null,
		WaitingForNextRelease = null,
		WaitingForNextPress = null,
	}

	private bool m_SubscribedToAll; //Field offset: 0x10
	private bool m_OnActionChangeHooked; //Field offset: 0x11
	private InlinedArray<InputAction> m_SubscribedActions; //Field offset: 0x18
	private InlinedArray<InputActionMap> m_SubscribedActionMaps; //Field offset: 0x30
	private InputEventBuffer m_EventBuffer; //Field offset: 0x48
	private InlinedArray<InputActionState> m_ActionMapStates; //Field offset: 0x68
	private InlinedArray<InputActionState> m_ActionMapStateClones; //Field offset: 0x80
	private Action<CallbackContext> m_CallbackDelegate; //Field offset: 0x98
	private Action<object, InputActionChange> m_ActionChangeDelegate; //Field offset: 0xA0

	public InputEventBuffer buffer
	{
		 get { } //Length: 16
	}

	public int count
	{
		 get { } //Length: 8
	}

	public InputActionTrace() { }

	public InputActionTrace(InputAction action) { }

	public InputActionTrace(InputActionMap actionMap) { }

	public void Clear() { }

	private void CloneActionStateBeforeBindingsChange(InputActionMap actionMap) { }

	public void Dispose() { }

	private void DisposeInternal() { }

	protected override void Finalize() { }

	public InputEventBuffer get_buffer() { }

	public int get_count() { }

	public IEnumerator<ActionEventPtr> GetEnumerator() { }

	private void HookOnActionChange() { }

	private void OnActionChange(object actionOrMapOrAsset, InputActionChange change) { }

	public void RecordAction(CallbackContext context) { }

	public void SubscribeTo(InputAction action) { }

	public void SubscribeTo(InputActionMap actionMap) { }

	public void SubscribeToAll() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

	private void UnhookOnActionChange() { }

	public void UnsubscribeFrom(InputAction action) { }

	public void UnsubscribeFrom(InputActionMap actionMap) { }

	public void UnsubscribeFromAll() { }

}

