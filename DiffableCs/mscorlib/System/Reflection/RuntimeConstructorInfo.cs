namespace System.Reflection;

internal class RuntimeConstructorInfo : ConstructorInfo, T
{
	internal nint mhandle; //Field offset: 0x10
	private string name; //Field offset: 0x18
	private Type reftype; //Field offset: 0x20

	public override MethodAttributes Attributes
	{
		 get { } //Length: 8
	}

	internal BindingFlags BindingFlags
	{
		 get { } //Length: 8
	}

	public override CallingConventions CallingConvention
	{
		 get { } //Length: 44
	}

	public override bool ContainsGenericParameters
	{
		 get { } //Length: 44
	}

	public override Type DeclaringType
	{
		 get { } //Length: 44
	}

	public override bool IsSecurityCritical
	{
		 get { } //Length: 8
	}

	public override int MetadataToken
	{
		 get { } //Length: 4
	}

	public override RuntimeMethodHandle MethodHandle
	{
		 get { } //Length: 8
	}

	public override Module Module
	{
		 get { } //Length: 4
	}

	public override string Name
	{
		 get { } //Length: 20
	}

	public override Type ReflectedType
	{
		 get { } //Length: 8
	}

	private RuntimeType ReflectedTypeInternal
	{
		 get { } //Length: 132
	}

	public RuntimeConstructorInfo() { }

	private object DoInvoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	public override MethodAttributes get_Attributes() { }

	internal BindingFlags get_BindingFlags() { }

	public override CallingConventions get_CallingConvention() { }

	public override bool get_ContainsGenericParameters() { }

	private static int get_core_clr_security_level() { }

	public override Type get_DeclaringType() { }

	public override bool get_IsSecurityCritical() { }

	internal static int get_metadata_token(RuntimeConstructorInfo method) { }

	public override int get_MetadataToken() { }

	public override RuntimeMethodHandle get_MethodHandle() { }

	public override Module get_Module() { }

	public override string get_Name() { }

	public override Type get_ReflectedType() { }

	private RuntimeType get_ReflectedTypeInternal() { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public override object[] GetCustomAttributes(bool inherit) { }

	public override MethodImplAttributes GetMethodImplementationFlags() { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override ParameterInfo[] GetParameters() { }

	internal override int GetParametersCount() { }

	internal override ParameterInfo[] GetParametersInternal() { }

	internal RuntimeModule GetRuntimeModule() { }

	internal object InternalInvoke(object obj, object[] parameters, out Exception exc) { }

	public object InternalInvoke(object obj, object[] parameters, bool wrapExceptions) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	internal void SerializationInvoke(object target, SerializationInfo info, StreamingContext context) { }

	internal string SerializationToString() { }

	public override string ToString() { }

}

