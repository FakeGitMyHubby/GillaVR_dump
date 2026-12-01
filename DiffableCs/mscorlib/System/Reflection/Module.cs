namespace System.Reflection;

public abstract class Module : T, IElementReaderWriter<T>, T
{
	public static readonly TypeFilter FilterTypeName; //Field offset: 0x0
	private const BindingFlags DefaultLookup = null; //Field offset: 0x0
	public static readonly TypeFilter FilterTypeNameIgnoreCase; //Field offset: 0x8

	public virtual Assembly Assembly
	{
		 get { } //Length: 40
	}

	public virtual string FullyQualifiedName
	{
		 get { } //Length: 40
	}

	public virtual Guid ModuleVersionId
	{
		 get { } //Length: 40
	}

	public virtual string ScopeName
	{
		 get { } //Length: 40
	}

	private static Module() { }

	protected Module() { }

	public override bool Equals(object o) { }

	private static bool FilterTypeNameIgnoreCaseImpl(Type cls, object filterCriteria) { }

	private static bool FilterTypeNameImpl(Type cls, object filterCriteria) { }

	public virtual Assembly get_Assembly() { }

	public virtual string get_FullyQualifiedName() { }

	public virtual Guid get_ModuleVersionId() { }

	public virtual string get_ScopeName() { }

	public virtual object[] GetCustomAttributes(bool inherit) { }

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public override int GetHashCode() { }

	internal virtual Guid GetModuleVersionId() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	public virtual bool IsResource() { }

	public static bool op_Equality(Module left, Module right) { }

	public override string ToString() { }

}

