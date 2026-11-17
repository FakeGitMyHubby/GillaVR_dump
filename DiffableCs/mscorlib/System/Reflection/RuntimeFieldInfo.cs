namespace System.Reflection;

internal class RuntimeFieldInfo : RtFieldInfo, T
{
	internal nint klass; //Field offset: 0x10
	internal RuntimeFieldHandle fhandle; //Field offset: 0x18
	private string name; //Field offset: 0x20
	private Type type; //Field offset: 0x28
	private FieldAttributes attrs; //Field offset: 0x30

	public override FieldAttributes Attributes
	{
		 get { } //Length: 8
	}

	internal BindingFlags BindingFlags
	{
		 get { } //Length: 8
	}

	public override Type DeclaringType
	{
		 get { } //Length: 8
	}

	public override RuntimeFieldHandle FieldHandle
	{
		 get { } //Length: 8
	}

	public override Type FieldType
	{
		 get { } //Length: 104
	}

	public override int MetadataToken
	{
		 get { } //Length: 4
	}

	public override Module Module
	{
		 get { } //Length: 4
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public override Type ReflectedType
	{
		 get { } //Length: 8
	}

	private RuntimeType ReflectedTypeInternal
	{
		 get { } //Length: 132
	}

	public RuntimeFieldInfo() { }

	internal override void CheckConsistency(object target) { }

	private void CheckGeneric() { }

	public override FieldAttributes get_Attributes() { }

	internal BindingFlags get_BindingFlags() { }

	public override Type get_DeclaringType() { }

	public override RuntimeFieldHandle get_FieldHandle() { }

	public override Type get_FieldType() { }

	internal static int get_metadata_token(RuntimeFieldInfo monoField) { }

	public override int get_MetadataToken() { }

	public override Module get_Module() { }

	public override string get_Name() { }

	public override Type get_ReflectedType() { }

	private RuntimeType get_ReflectedTypeInternal() { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public override object[] GetCustomAttributes(bool inherit) { }

	internal RuntimeType GetDeclaringTypeInternal() { }

	internal override int GetFieldOffset() { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private Type GetParentType(bool declaring) { }

	public override object GetRawConstantValue() { }

	internal RuntimeModule GetRuntimeModule() { }

	public override object GetValue(object obj) { }

	private object GetValueInternal(object obj) { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	private Type ResolveType() { }

	public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public override void SetValueDirect(TypedReference obj, object value) { }

	private static void SetValueInternal(FieldInfo fi, object obj, object value) { }

	public override string ToString() { }

	internal override object UnsafeGetValue(object obj) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	internal override void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

}

