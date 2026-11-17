namespace UnityEngine.UIElements;

public class FocusOutEvent
{
	internal struct DynamicCallbackList
	{
		private TrickleDown m_UseTrickleDown; //Field offset: 0x0
		[NotNull]
		private EventCallbackList m_Callbacks; //Field offset: 0x8
		[CanBeNull]
		private EventCallbackList m_TemporaryCallbacks; //Field offset: 0x10
		[CanBeNull]
		private List<EventCallbackFunctorBase> m_UnregisteredCallbacksDuringInvoke; //Field offset: 0x18
		private int m_IsInvoking; //Field offset: 0x20

		private void BeginInvoke() { }

		public void Clear() { }

		public static DynamicCallbackList Create(TrickleDown useTrickleDown) { }

		private void EndInvoke() { }

		[IsReadOnly]
		[NotNull]
		public EventCallbackList GetCallbackListForReading() { }

		[NotNull]
		public EventCallbackList GetCallbackListForWriting() { }

		public void Invoke(EventBase evt, BaseVisualElementPanel panel, VisualElement target) { }

		public bool UnregisterCallback(long eventTypeId, Delegate callback) { }

	}


	private static FocusOutEvent() { }

	public FocusOutEvent() { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

}

