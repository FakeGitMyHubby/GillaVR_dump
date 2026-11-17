namespace UnityEngine.UI;

public static class DefaultControls
{
	[CompilerGenerated]
	private sealed class <OnFinishSubmit>d__9 : IEnumerable<TValue>, T, IEnumerable<TExisting>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Button <>4__this; //Field offset: 0x20
		private float <fadeTime>5__2; //Field offset: 0x28
		private float <elapsedTime>5__3; //Field offset: 0x2C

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
		public <OnFinishSubmit>d__9(int <>1__state) { }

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

	private class DefaultRuntimeFactory : T
	{
		public static IFactoryControls Default; //Field offset: 0x0

		private static DefaultRuntimeFactory() { }

		public DefaultRuntimeFactory() { }

		public GameObject CreateGameObject(string name, Type[] components) { }

	}

	public interface IFactoryControls
	{

		public GameObject CreateGameObject(string name, Type[] components) { }

	}

	private static IFactoryControls m_CurrentFactory; //Field offset: 0x0
	private const float kWidth = null; //Field offset: 0x0
	private const float kThickHeight = null; //Field offset: 0x0
	private const float kThinHeight = null; //Field offset: 0x0
	private static Vector2 s_ThickElementSize; //Field offset: 0x8
	private static Vector2 s_ThinElementSize; //Field offset: 0x10
	private static Vector2 s_ImageElementSize; //Field offset: 0x18
	private static Color s_DefaultSelectableColor; //Field offset: 0x20
	private static Color s_PanelColor; //Field offset: 0x30
	private static Color s_TextColor; //Field offset: 0x40

	public static IFactoryControls factory
	{
		 get { } //Length: 88
	}

	private static DefaultControls() { }

	public static GameObject CreateButton(Resources resources) { }

	public static GameObject CreateDropdown(Resources resources) { }

	public static GameObject CreateImage(Resources resources) { }

	public static GameObject CreateInputField(Resources resources) { }

	public static GameObject CreatePanel(Resources resources) { }

	public static GameObject CreateRawImage(Resources resources) { }

	public static GameObject CreateRaycastReceiver(Resources resources) { }

	public static GameObject CreateScrollbar(Resources resources) { }

	public static GameObject CreateScrollView(Resources resources) { }

	public static GameObject CreateSlider(Resources resources) { }

	public static GameObject CreateText(Resources resources) { }

	public static GameObject CreateToggle(Resources resources) { }

	private static GameObject CreateUIElementRoot(string name, Vector2 size, Type[] components) { }

	private static GameObject CreateUIObject(string name, GameObject parent, Type[] components) { }

	public static IFactoryControls get_factory() { }

	private static void SetDefaultColorTransitionValues(Selectable slider) { }

	private static void SetDefaultTextValues(Text lbl) { }

	private static void SetLayerRecursively(GameObject go, int layer) { }

	private static void SetParentAndAlign(GameObject child, GameObject parent) { }

}

