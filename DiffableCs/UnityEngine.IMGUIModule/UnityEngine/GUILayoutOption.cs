namespace UnityEngine;

public sealed class GUILayoutOption
{
	private sealed class LayoutedWindow
	{
		private readonly WindowFunction m_Func; //Field offset: 0x10
		private readonly Rect m_ScreenRect; //Field offset: 0x18
		private readonly GUILayoutOption[] m_Options; //Field offset: 0x28
		private readonly GUIStyle m_Style; //Field offset: 0x30

		internal LayoutedWindow(WindowFunction f, Rect screenRect, GUIContent content, GUILayoutOption[] options, GUIStyle style) { }

		public void DoWindow(int windowID) { }

	}

	internal Type type; //Field offset: 0x10
	internal object value; //Field offset: 0x18

	internal GUILayoutOption(Type type, object value) { }

}

