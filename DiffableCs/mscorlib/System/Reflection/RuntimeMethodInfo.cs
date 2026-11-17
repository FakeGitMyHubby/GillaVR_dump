namespace System.Reflection;

internal class RuntimeMethodInfo : MethodInfo, TSource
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
		 get { } //Length: 212
	}

	public override Type DeclaringType
	{
		 get { } //Length: 44
	}

	public override bool IsGenericMethod
	{
		 get { } //Length: 4
	}

	public override bool IsGenericMethodDefinition
	{
		 get { } //Length: 4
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

	public override ParameterInfo ReturnParameter
	{
		 get { } //Length: 4
	}

	public override Type ReturnType
	{
		 get { } //Length: 44
	}

	internal RuntimeMethodInfo() { }

	internal static void ConvertValues(Binder binder, object[] args, ParameterInfo[] pinfo, CultureInfo culture, BindingFlags invokeAttr) { }

	public override Delegate CreateDelegate(Type delegateType) { }

	public override Delegate CreateDelegate(Type delegateType, object target) { }

	internal override string FormatNameAndSig(bool serialization) { }

	public override MethodAttributes get_Attributes() { }

	internal static RuntimeMethodInfo get_base_method(RuntimeMethodInfo method, bool definition) { }

	internal BindingFlags get_BindingFlags() { }

	public override CallingConventions get_CallingConvention() { }

	public override bool get_ContainsGenericParameters() { }

	private static int get_core_clr_security_level() { }

	public override Type get_DeclaringType() { }

	public override bool get_IsGenericMethod() { }

	public override bool get_IsGenericMethodDefinition() { }

	public override bool get_IsSecurityCritical() { }

	internal static int get_metadata_token(RuntimeMethodInfo method) { }

	public override int get_MetadataToken() { }

	public override RuntimeMethodHandle get_MethodHandle() { }

	public override Module get_Module() { }

	internal static string get_name(MethodBase method) { }

	public override string get_Name() { }

	public override Type get_ReflectedType() { }

	private RuntimeType get_ReflectedTypeInternal() { }

	public override ParameterInfo get_ReturnParameter() { }

	public override Type get_ReturnType() { }

	public override MethodInfo GetBaseDefinition() { }

	internal MethodInfo GetBaseMethod() { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public override object[] GetCustomAttributes(bool inherit) { }

	private CustomAttributeData GetDllImportAttributeData() { }

	public override Type[] GetGenericArguments() { }

	public override MethodInfo GetGenericMethodDefinition() { }

	private MethodInfo GetGenericMethodDefinition_impl() { }

	internal static MethodBase GetMethodFromHandleInternalType(nint method_handle, nint type_handle) { }

	private static MethodBase GetMethodFromHandleInternalType_native(nint method_handle, nint type_handle, bool genericCheck) { }

	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle) { }

	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle, RuntimeTypeHandle reflectedType) { }

	public override MethodImplAttributes GetMethodImplementationFlags() { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override ParameterInfo[] GetParameters() { }

	internal override int GetParametersCount() { }

	internal override ParameterInfo[] GetParametersInternal() { }

	internal void GetPInvoke(out PInvokeAttributes flags, out string entryPoint, out string dllName) { }

	internal object[] GetPseudoCustomAttributes() { }

	internal CustomAttributeData[] GetPseudoCustomAttributesData() { }

	internal RuntimeModule GetRuntimeModule() { }

	internal object InternalInvoke(object obj, object[] parameters, out Exception exc) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	public override MethodInfo MakeGenericMethod(Type[] methodInstantiation) { }

	private MethodInfo MakeGenericMethod_impl(Type[] types) { }

	internal string SerializationToString() { }

	public override string ToString() { }

}

