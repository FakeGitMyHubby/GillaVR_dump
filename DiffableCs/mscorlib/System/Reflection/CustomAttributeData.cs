namespace System.Reflection;

[ComVisible(True)]
public class CustomAttributeData
{
	[CompilerGenerated]
	private sealed class <get_DefinedTypes>d__120 : TSource, T, TSource, T, TSource
	{
		private int <>1__state; //Field offset: 0x10
		private TypeInfo <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Assembly <>4__this; //Field offset: 0x28
		private Type[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38

		private TypeInfo System.Collections.Generic.IEnumerator<System.Reflection.TypeInfo>.Current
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
		public <get_DefinedTypes>d__120(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TypeInfo> System.Collections.Generic.IEnumerable<System.Reflection.TypeInfo>.GetEnumerator() { }

		[DebuggerHidden]
		private TypeInfo System.Collections.Generic.IEnumerator<System.Reflection.TypeInfo>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private ConstructorInfo ctorInfo; //Field offset: 0x10
	private IList<CustomAttributeTypedArgument> ctorArgs; //Field offset: 0x18
	private IList<CustomAttributeNamedArgument> namedArgs; //Field offset: 0x20
	private LazyCAttrData lazyData; //Field offset: 0x28

	public Type AttributeType
	{
		 get { } //Length: 28
	}

	[ComVisible(True)]
	public virtual ConstructorInfo Constructor
	{
		 get { } //Length: 8
	}

	[ComVisible(True)]
	public virtual IList<CustomAttributeTypedArgument> ConstructorArguments
	{
		 get { } //Length: 24
	}

	public virtual IList<CustomAttributeNamedArgument> NamedArguments
	{
		 get { } //Length: 24
	}

	protected CustomAttributeData() { }

	internal CustomAttributeData(ConstructorInfo ctorInfo, Assembly assembly, nint data, uint data_length) { }

	internal CustomAttributeData(ConstructorInfo ctorInfo) { }

	internal CustomAttributeData(ConstructorInfo ctorInfo, IList<CustomAttributeTypedArgument> ctorArgs, IList<CustomAttributeNamedArgument> namedArgs) { }

	public override bool Equals(object obj) { }

	public Type get_AttributeType() { }

	public virtual ConstructorInfo get_Constructor() { }

	public virtual IList<CustomAttributeTypedArgument> get_ConstructorArguments() { }

	public virtual IList<CustomAttributeNamedArgument> get_NamedArguments() { }

	public static IList<CustomAttributeData> GetCustomAttributes(ParameterInfo target) { }

	public static IList<CustomAttributeData> GetCustomAttributes(Module target) { }

	public static IList<CustomAttributeData> GetCustomAttributes(Assembly target) { }

	public static IList<CustomAttributeData> GetCustomAttributes(MemberInfo target) { }

	internal static IList<CustomAttributeData> GetCustomAttributesInternal(RuntimeType target) { }

	public override int GetHashCode() { }

	private void ResolveArguments() { }

	private static void ResolveArgumentsInternal(ConstructorInfo ctor, Assembly assembly, nint data, uint data_length, out object[] ctorArgs, out object[] namedArgs) { }

	public override string ToString() { }

	private static T[] UnboxValues(object[] values) { }

}

