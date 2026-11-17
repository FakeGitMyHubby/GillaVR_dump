namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Button", 30)]
[UGUIHelpURL("Button")]
public class Button : Selectable, T, IEnumerable<TSource>, T
{
	public class ButtonClickedEvent : UnityEvent
	{

		public ButtonClickedEvent() { }

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	[FormerlySerializedAs("onClick")]
	[SerializeField]
	private ButtonClickedEvent m_OnClick; //Field offset: 0x100

	public ButtonClickedEvent onClick
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	protected Button() { }

	public ButtonClickedEvent get_onClick() { }

	[IteratorStateMachine(typeof(<OnFinishSubmit>d__9))]
	private IEnumerator OnFinishSubmit() { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	public virtual void OnSubmit(BaseEventData eventData) { }

	private void Press() { }

	public void set_onClick(ButtonClickedEvent value) { }

}

