namespace Unity.Properties;

public static class PropertyContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TSrcValue> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetValueVisitor<TSrcValue> <.cctor>b__5_0() { }

		internal void <.cctor>b__5_1(GetValueVisitor<TSrcValue> v) { }

	}

	private class GetPropertyVisitor : PathVisitor
	{
		public static readonly ObjectPool<GetPropertyVisitor> Pool; //Field offset: 0x0
		public IProperty Property; //Field offset: 0xB8

		private static GetPropertyVisitor() { }

		public GetPropertyVisitor() { }

		public override void Reset() { }

		protected override void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

	}


	public static void Accept(IPropertyBagVisitor visitor, ref TContainer container, VisitParameters parameters = null) { }

	public static bool TryAccept(IPropertyBagVisitor visitor, ref TContainer container, VisitParameters parameters = null) { }

	public static bool TryAccept(IPropertyBagVisitor visitor, ref TContainer container, out VisitReturnCode returnCode, VisitParameters parameters = null) { }

	public static bool TryGetProperty(ref TContainer container, in PropertyPath path, out IProperty property) { }

	public static bool TryGetProperty(ref TContainer container, in PropertyPath path, out IProperty property, out VisitReturnCode returnCode) { }

	public static bool TryGetValue(ref TContainer container, string name, out TValue value) { }

	public static bool TryGetValue(ref TContainer container, in PropertyPath path, out TValue value, out VisitReturnCode returnCode) { }

}

