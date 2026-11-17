namespace UnityEngine.UIElements;

public abstract class CallbackEventHandler : T
{
	internal bool isIMGUIContainer; //Field offset: 0x10
	internal EventCallbackRegistry m_CallbackRegistry; //Field offset: 0x18

	protected CallbackEventHandler() { }

	private void AddEventCategories(CallbackOptions callbackOptions) { }

	[EventInterest(0)]
	[Obsolete("Use HandleEventBubbleUp. Before proceeding, make sure you understand the latest changes to UIToolkit event propagation rules by visiting Unity's manual page https://docs.unity3d.com/Manual/UIE-Events-Dispatching.html")]
	protected virtual void ExecuteDefaultAction(EventBase evt) { }

	[EventInterest(0)]
	[Obsolete("Use HandleEventBubbleUp. Before proceeding, make sure you understand the latest changes to UIToolkit event propagation rules by visiting Unity's manual page https://docs.unity3d.com/Manual/UIE-Events-Dispatching.html")]
	protected virtual void ExecuteDefaultActionAtTarget(EventBase evt) { }

	internal void ExecuteDefaultActionAtTargetInternal(EventBase evt) { }

	[EventInterest(0)]
	[Obsolete("Use HandleEventBubbleUpDisabled.")]
	internal virtual void ExecuteDefaultActionDisabled(EventBase evt) { }

	[EventInterest(0)]
	[Obsolete("Use HandleEventBubbleUpDisabled.")]
	internal virtual void ExecuteDefaultActionDisabledAtTarget(EventBase evt) { }

	internal void ExecuteDefaultActionDisabledAtTargetInternal(EventBase evt) { }

	internal void ExecuteDefaultActionDisabledInternal(EventBase evt) { }

	internal void ExecuteDefaultActionInternal(EventBase evt) { }

	[EventInterest(0)]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[EventInterest(0)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal virtual void HandleEventBubbleUpDisabled(EventBase evt) { }

	internal void HandleEventBubbleUpInternal(EventBase evt) { }

	[EventInterest(0)]
	protected virtual void HandleEventTrickleDown(EventBase evt) { }

	[EventInterest(0)]
	internal virtual void HandleEventTrickleDownDisabled(EventBase evt) { }

	internal void HandleEventTrickleDownInternal(EventBase evt) { }

	protected void NotifyPropertyChanged(in BindingId property) { }

	public void RegisterCallback(EventCallback<TEventType> callback, CallbackOptions callbackOptions) { }

	public void RegisterCallback(EventCallback<TEventType, TUserArgsType> callback, TUserArgsType userArgs, TrickleDown useTrickleDown = null) { }

	public void RegisterCallback(EventCallback<TEventType> callback, TrickleDown useTrickleDown = null) { }

	public void RegisterCallbackOnce(EventCallback<TEventType> callback, TrickleDown useTrickleDown = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal abstract void SendEvent(EventBase e, DispatchMode dispatchMode) { }

	public abstract void SendEvent(EventBase e) { }

	public void UnregisterCallback(EventCallback<TEventType, TUserArgsType> callback, TrickleDown useTrickleDown = null) { }

	public void UnregisterCallback(EventCallback<TEventType> callback, TrickleDown useTrickleDown = null) { }

}

