namespace Unity.Properties;

public static class TypeConversion
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static TypeConverter<string, Guid> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Guid <Register>b__0_0(ref string g) { }

	}

	private static class PrimitiveConverters
	{
		[IsReadOnly]
		private struct PropertyScope : T
		{
			private readonly PathVisitor m_Visitor; //Field offset: 0x0
			private readonly IProperty m_Property; //Field offset: 0x8

			public PropertyScope(PathVisitor visitor, IProperty property) { }

			public void Dispose() { }

		}


		public static void Register() { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal struct Unsafe
	{

		public static void LazyRegister(Type source, Type destination, Func<Delegate> getConverterDelegate) { }

	}

	private static readonly ConversionRegistry s_GlobalConverters; //Field offset: 0x0

	private static TypeConversion() { }

	private static bool IsNumericType(Type t) { }

	public static bool TryConvert(ref TSource source, out TDestination destination) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool TryConvert(in ConversionRegistry registry, ref TSource source, out TDestination destination) { }

	private static bool TryConvertEnum(ref TSource source, out TDestination destination) { }

	private static bool TryConvertNullable(ref TSource source, out TDestination destination) { }

	private static bool TryConvertToUnityEngineObject(TSource source, out TDestination destination) { }

}

