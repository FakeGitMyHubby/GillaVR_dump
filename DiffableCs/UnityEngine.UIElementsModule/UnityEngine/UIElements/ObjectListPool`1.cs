namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class ObjectListPool`1
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal List<VisualElement> <.cctor>b__4_0() { }

	}

	private static ObjectPool<List<T>> pool; //Field offset: 0x0

	private static ObjectListPool`1() { }

	public static List<T> Get() { }

	public static void Release(List<T> elements) { }

}

