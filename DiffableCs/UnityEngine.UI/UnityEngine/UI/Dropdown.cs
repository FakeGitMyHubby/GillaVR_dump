namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Legacy/Dropdown", 102)]
[RequireComponent(typeof(RectTransform))]
[UGUIHelpURL("Dropdown")]
public class Dropdown : Selectable, IEnumerable<TResult>, T, IEnumerable<TResult2>, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		public DropdownItem item; //Field offset: 0x10
		public Dropdown <>4__this; //Field offset: 0x18

		public <>c__DisplayClass63_0() { }

		internal void <Show>b__0(bool x) { }

	}

	public class DropdownEvent
	{

		public DropdownEvent() { }

	}

	protected internal class DropdownItem : MonoBehaviour, IEnumerable<TResult>, T, IEnumerable<TResult>
	{
		[SerializeField]
		private Text m_Text; //Field offset: 0x20
		[SerializeField]
		private Image m_Image; //Field offset: 0x28
		[SerializeField]
		private RectTransform m_RectTransform; //Field offset: 0x30
		[SerializeField]
		private Toggle m_Toggle; //Field offset: 0x38

		public Image image
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public RectTransform rectTransform
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Text text
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Toggle toggle
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public DropdownItem() { }

		public Image get_image() { }

		public RectTransform get_rectTransform() { }

		public Text get_text() { }

		public Toggle get_toggle() { }

		public virtual void OnCancel(BaseEventData eventData) { }

		public virtual void OnPointerEnter(PointerEventData eventData) { }

		public void set_image(Image value) { }

		public void set_rectTransform(RectTransform value) { }

		public void set_text(Text value) { }

		public void set_toggle(Toggle value) { }

	}

	public class OptionData
	{
		[SerializeField]
		private string m_Text; //Field offset: 0x10
		[SerializeField]
		private Sprite m_Image; //Field offset: 0x18

		public Sprite image
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string text
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public OptionData() { }

		public OptionData(string text) { }

		public OptionData(Sprite image) { }

		public OptionData(string text, Sprite image) { }

		public Sprite get_image() { }

		public string get_text() { }

		public void set_image(Sprite value) { }

		public void set_text(string value) { }

	}

	public class OptionDataList
	{
		[SerializeField]
		private List<OptionData> m_Options; //Field offset: 0x10

		public List<OptionData> options
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public OptionDataList() { }

		public List<OptionData> get_options() { }

		public void set_options(List<OptionData> value) { }

	}

	public struct Resources
	{
		public Sprite standard; //Field offset: 0x0
		public Sprite background; //Field offset: 0x8
		public Sprite inputField; //Field offset: 0x10
		public Sprite knob; //Field offset: 0x18
		public Sprite checkmark; //Field offset: 0x20
		public Sprite dropdown; //Field offset: 0x28
		public Sprite mask; //Field offset: 0x30

	}

	private const int kHighSortingLayer = null; //Field offset: 0x0
	private static OptionData s_NoOptionData; //Field offset: 0x0
	[SerializeField]
	private RectTransform m_Template; //Field offset: 0x100
	[SerializeField]
	private Text m_CaptionText; //Field offset: 0x108
	[SerializeField]
	private Image m_CaptionImage; //Field offset: 0x110
	[SerializeField]
	[Space]
	private Text m_ItemText; //Field offset: 0x118
	[SerializeField]
	private Image m_ItemImage; //Field offset: 0x120
	[SerializeField]
	[Space]
	private int m_Value; //Field offset: 0x128
	[SerializeField]
	[Space]
	private OptionDataList m_Options; //Field offset: 0x130
	[SerializeField]
	[Space]
	private DropdownEvent m_OnValueChanged; //Field offset: 0x138
	[SerializeField]
	private float m_AlphaFadeSpeed; //Field offset: 0x140
	private GameObject m_Dropdown; //Field offset: 0x148
	private GameObject m_Blocker; //Field offset: 0x150
	private List<DropdownItem> m_Items; //Field offset: 0x158
	private TweenRunner<FloatTween> m_AlphaTweenRunner; //Field offset: 0x160
	private bool validTemplate; //Field offset: 0x168

	public float alphaFadeSpeed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Image captionImage
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public Text captionText
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public Image itemImage
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public Text itemText
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public DropdownEvent onValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public List<OptionData> options
	{
		 get { } //Length: 24
		 set { } //Length: 40
	}

	public RectTransform template
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public int value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static Dropdown() { }

	protected Dropdown() { }

	private DropdownItem AddItem(OptionData data, bool selected, DropdownItem itemTemplate, List<DropdownItem> items) { }

	public void AddOptions(List<Sprite> options) { }

	public void AddOptions(List<string> options) { }

	public void AddOptions(List<OptionData> options) { }

	private void AlphaFadeList(float duration, float start, float end) { }

	private void AlphaFadeList(float duration, float alpha) { }

	protected override void Awake() { }

	public void ClearOptions() { }

	protected virtual GameObject CreateBlocker(Canvas rootCanvas) { }

	protected virtual GameObject CreateDropdownList(GameObject template) { }

	protected virtual DropdownItem CreateItem(DropdownItem itemTemplate) { }

	[IteratorStateMachine(typeof(<DelayedDestroyDropdownList>d__75))]
	private IEnumerator DelayedDestroyDropdownList(float delay) { }

	protected virtual void DestroyBlocker(GameObject blocker) { }

	protected virtual void DestroyDropdownList(GameObject dropdownList) { }

	protected virtual void DestroyItem(DropdownItem item) { }

	public float get_alphaFadeSpeed() { }

	public Image get_captionImage() { }

	public Text get_captionText() { }

	public Image get_itemImage() { }

	public Text get_itemText() { }

	public DropdownEvent get_onValueChanged() { }

	public List<OptionData> get_options() { }

	public RectTransform get_template() { }

	public int get_value() { }

	private static T GetOrAddComponent(GameObject go) { }

	public void Hide() { }

	private void ImmediateDestroyDropdownList() { }

	public virtual void OnCancel(BaseEventData eventData) { }

	protected override void OnDisable() { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	private void OnSelectItem(Toggle toggle) { }

	public virtual void OnSubmit(BaseEventData eventData) { }

	public void RefreshShownValue() { }

	private void Set(int value, bool sendCallback = null) { }

	public void set_alphaFadeSpeed(float value) { }

	public void set_captionImage(Image value) { }

	public void set_captionText(Text value) { }

	public void set_itemImage(Image value) { }

	public void set_itemText(Text value) { }

	public void set_onValueChanged(DropdownEvent value) { }

	public void set_options(List<OptionData> value) { }

	public void set_template(RectTransform value) { }

	public void set_value(int value) { }

	private void SetAlpha(float alpha) { }

	private void SetupTemplate(Canvas rootCanvas) { }

	public void SetValueWithoutNotify(int input) { }

	public void Show() { }

	protected override void Start() { }

}

