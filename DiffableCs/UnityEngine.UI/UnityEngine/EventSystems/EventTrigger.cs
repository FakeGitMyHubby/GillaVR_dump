namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Event Trigger")]
[UGUIHelpURL("EventTrigger")]
public class EventTrigger : MonoBehaviour, IEnumerable<IProperty<KeyValuePair<TKey, TValue>>>, T, IEnumerable<IProperty<KeyValuePair<TKey, TValue>>>, T, IEnumerable<KVPair<TKey, TValue>>, T, IEnumerable<KVPair<TKey, TValue>>, T, IEnumerable<KdTreeNode<TKey, TValue>>, T, IEnumerable<KdTreeNode<TKey, TValue>>, T, IEnumerable<KeyValuePair<TKey, TValue>>, T, IEnumerable<KeyValuePair<TKey, TValue>>, T, IEnumerable<KeyValuePair<TKey, TValue>>, T
{
	public class TriggerEvent
	{

		public TriggerEvent() { }

	}

	private struct UIToolkitOverrideConfigOld
	{
		public EventSystem activeEventSystem; //Field offset: 0x0
		public bool sendEvents; //Field offset: 0x8
		public bool createPanelGameObjectsOnStart; //Field offset: 0x9

	}

	[FormerlySerializedAs("delegates")]
	[SerializeField]
	private List<Entry> m_Delegates; //Field offset: 0x20

	[EditorBrowsable(1)]
	[Obsolete("Please use triggers instead (UnityUpgradable) -> triggers", True)]
	public List<Entry> delegates
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public List<Entry> triggers
	{
		 get { } //Length: 132
		 set { } //Length: 8
	}

	protected EventTrigger() { }

	private void Execute(EventTriggerType id, BaseEventData eventData) { }

	public List<Entry> get_delegates() { }

	public List<Entry> get_triggers() { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	public virtual void OnCancel(BaseEventData eventData) { }

	public virtual void OnDeselect(BaseEventData eventData) { }

	public virtual void OnDrag(PointerEventData eventData) { }

	public virtual void OnDrop(PointerEventData eventData) { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

	public virtual void OnMove(AxisEventData eventData) { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	public virtual void OnPointerEnter(PointerEventData eventData) { }

	public virtual void OnPointerExit(PointerEventData eventData) { }

	public virtual void OnPointerUp(PointerEventData eventData) { }

	public virtual void OnScroll(PointerEventData eventData) { }

	public virtual void OnSelect(BaseEventData eventData) { }

	public virtual void OnSubmit(BaseEventData eventData) { }

	public virtual void OnUpdateSelected(BaseEventData eventData) { }

	public void set_delegates(List<Entry> value) { }

	public void set_triggers(List<Entry> value) { }

}

