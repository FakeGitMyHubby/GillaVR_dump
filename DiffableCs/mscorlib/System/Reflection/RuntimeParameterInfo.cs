namespace System.Reflection;

[ClassInterface(0)]
[ComDefaultInterface(typeof(_ParameterInfo))]
[ComVisible(True)]
internal class RuntimeParameterInfo : ParameterInfo
{
	internal MarshalAsAttribute marshalAs; //Field offset: 0x40

	public override object DefaultValue
	{
		 get { } //Length: 852
	}

	internal RuntimeParameterInfo(string name, Type type, int position, int attrs, object defaultValue, MemberInfo member, MarshalAsAttribute marshalAs) { }

	internal RuntimeParameterInfo(ParameterInfo pinfo, MemberInfo member) { }

	internal RuntimeParameterInfo(Type type, MemberInfo member, MarshalAsAttribute marshalAs) { }

	internal static void FormatParameters(StringBuilder sb, ParameterInfo[] p, CallingConventions callingConvention, bool serialization) { }

	public override object get_DefaultValue() { }

	public override object[] GetCustomAttributes(bool inherit) { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	internal object GetDefaultValueImpl(ParameterInfo pinfo) { }

	internal object[] GetPseudoCustomAttributes() { }

	internal CustomAttributeData[] GetPseudoCustomAttributesData() { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	internal static ParameterInfo New(ParameterInfo pinfo, MemberInfo member) { }

	internal static ParameterInfo New(Type type, MemberInfo member, MarshalAsAttribute marshalAs) { }

}

