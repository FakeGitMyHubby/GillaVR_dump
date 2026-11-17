namespace Liv.Lck.UI;

public class LckChoiceButton : MonoBehaviour
{
	private static readonly Color TextColor; //Field offset: 0x0
	[CompilerGenerated]
	private Action<int> OnSelectionChanged; //Field offset: 0x20
	[Header("Settings")]
	[SerializeField]
	private string _title; //Field offset: 0x28
	[SerializeField]
	private string _leftLabel; //Field offset: 0x30
	[SerializeField]
	private string _rightLabel; //Field offset: 0x38
	[SerializeField]
	private int _selectedIndex; //Field offset: 0x40
	[SerializeField]
	private LckButtonColors _colors; //Field offset: 0x48
	[SerializeField]
	private LckButtonColors _colorsSelected; //Field offset: 0x50
	[Header("References")]
	[SerializeField]
	private TMP_Text _titleText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text _leftText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text _rightText; //Field offset: 0x68
	[SerializeField]
	private Image _leftBackground; //Field offset: 0x70
	[SerializeField]
	private Image _rightBackground; //Field offset: 0x78
	[SerializeField]
	private LckDoubleButtonTrigger _leftTrigger; //Field offset: 0x80
	[SerializeField]
	private LckDoubleButtonTrigger _rightTrigger; //Field offset: 0x88
	[Header("Audio")]
	[SerializeField]
	private LckDiscreetAudioController _audioController; //Field offset: 0x90

	public event Action<int> OnSelectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public int SelectedIndex
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private static LckChoiceButton() { }

	public LckChoiceButton() { }

	[CompilerGenerated]
	public void add_OnSelectionChanged(Action<int> value) { }

	public int get_SelectedIndex() { }

	private LckButtonColors GetColorsForSide(bool isRight) { }

	private void OnApplicationFocus(bool focus) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnEnter(bool isRight) { }

	private void OnExit(bool isRight) { }

	private void OnPressDown(bool isRight) { }

	private void OnPressUp(bool isRight, bool usingCollider) { }

	private void OnValidate() { }

	[CompilerGenerated]
	public void remove_OnSelectionChanged(Action<int> value) { }

	public void SelectLeft() { }

	public void SelectRight() { }

	public void set_SelectedIndex(int value) { }

	public void SetSelectedIndex(int index) { }

	private void UpdateVisuals() { }

}

