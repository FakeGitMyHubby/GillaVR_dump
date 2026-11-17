namespace UnityEngine.Rendering;

[AttributeUsage(256)]
public sealed class ReloadAttribute : Attribute
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__4_0(Dictionary<TKey, TValue> l) { }

	}


	public ReloadAttribute(string[] paths, Package package = null) { }

	public ReloadAttribute(string path, Package package = null) { }

	public ReloadAttribute(string pathFormat, int rangeMin, int rangeMax, Package package = null) { }

}

