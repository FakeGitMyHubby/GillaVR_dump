namespace TMPro;

public static class TMP_DefaultControls
{
	[CompilerGenerated]
	private sealed class <Start>d__2 : Func<SwitchCase, bool>, T, Func<TMP_Character, uint>
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public T tweenInfo; //Field offset: 0x0
		private float <elapsedTime>5__2; //Field offset: 0x0

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Start>d__2(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private const float kWidth = null; //Field offset: 0x0
	private const float kThickHeight = null; //Field offset: 0x0
	private const float kThinHeight = null; //Field offset: 0x0
	private static Vector2 s_TextElementSize; //Field offset: 0x0
	private static Vector2 s_ThickElementSize; //Field offset: 0x8
	private static Vector2 s_ThinElementSize; //Field offset: 0x10
	private static Color s_DefaultSelectableColor; //Field offset: 0x18
	private static Color s_TextColor; //Field offset: 0x28

	private static TMP_DefaultControls() { }

	private static T AddComponent(GameObject go) { }

	public static GameObject CreateButton(Resources resources) { }

	public static GameObject CreateDropdown(Resources resources) { }

	public static GameObject CreateInputField(Resources resources) { }

	public static GameObject CreateScrollbar(Resources resources) { }

	public static GameObject CreateText(Resources resources) { }

	private static GameObject CreateUIElementRoot(string name, Vector2 size) { }

	private static GameObject CreateUIObject(string name, GameObject parent) { }

	private static void SetDefaultColorTransitionValues(Selectable slider) { }

	private static void SetDefaultTextValues(TMP_Text lbl) { }

	private static void SetLayerRecursively(GameObject go, int layer) { }

	private static void SetParentAndAlign(GameObject child, GameObject parent) { }

}

