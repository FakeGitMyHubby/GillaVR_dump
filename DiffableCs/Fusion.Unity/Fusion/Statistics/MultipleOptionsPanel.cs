namespace Fusion.Statistics;

public class MultipleOptionsPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public MultilineGraph <>4__this; //Field offset: 0x10
		public int index; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <AddThreshold>b__0(bool visible) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0`1
	{
		public MultipleOptionsPanel <>4__this; //Field offset: 0x0
		public T[] options; //Field offset: 0x0
		public Func<T, string> defineButtonText; //Field offset: 0x0
		public Button buttonPrototype; //Field offset: 0x0
		public Action<T> buttonAction; //Field offset: 0x0
		public UnityAction <>9__4; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		internal void <Setup>b__1(string <p0>) { }

		internal void <Setup>b__4() { }

		internal void <Setup>g__UpdateDisplay|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1`1
	{
		public string searchText; //Field offset: 0x0
		public <>c__DisplayClass4_0<T> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass4_1`1() { }

		internal bool <Setup>b__2(T option) { }

	}

	public const int MAX_BUTTONS_COUNT = null; //Field offset: 0x0
	[SerializeField]
	private Text _label; //Field offset: 0x20
	[SerializeField]
	private Transform _content; //Field offset: 0x28
	[SerializeField]
	private InputField _searchInput; //Field offset: 0x30

	public MultipleOptionsPanel() { }

	public void Close() { }

	public void Setup(string label, T[] options, Func<T, string> defineButtonText, Action<T> buttonAction) { }

}

