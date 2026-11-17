namespace System;

internal static class MonoCustomAttrs
{
	private class DelegateEntry
	{
		private string type; //Field offset: 0x10
		private string assembly; //Field offset: 0x18
		private object target; //Field offset: 0x20
		private string targetTypeAssembly; //Field offset: 0x28
		private string targetTypeName; //Field offset: 0x30
		private string methodName; //Field offset: 0x38
		public DelegateEntry delegateEntry; //Field offset: 0x40

		public DelegateEntry(Delegate del, string targetLabel) { }

		public Delegate DeserializeDelegate(SerializationInfo info, int index) { }

	}

	[ThreadStatic]
	private static Dictionary<Type, AttributeUsageAttribute> usage_cache; //Field offset: 0x80000000
	private static Assembly corlib; //Field offset: 0x0
	private static readonly AttributeUsageAttribute DefaultAttributeUsage; //Field offset: 0x8

	private static MonoCustomAttrs() { }

	private static ICustomAttributeProvider GetBase(ICustomAttributeProvider obj) { }

	private static EventInfo GetBaseEventDefinition(RuntimeEventInfo evt) { }

	private static PropertyInfo GetBasePropertyDefinition(RuntimePropertyInfo property) { }

	internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, bool inherit) { }

	internal static object[] GetCustomAttributesBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly) { }

	internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj, bool inherit = null) { }

	internal static IList<CustomAttributeData> GetCustomAttributesDataBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly) { }

	private static CustomAttributeData[] GetCustomAttributesDataInternal(ICustomAttributeProvider obj) { }

	internal static Attribute[] GetCustomAttributesInternal(ICustomAttributeProvider obj, Type attributeType, bool pseudoAttrs) { }

	private static object[] GetPseudoCustomAttributes(Type type) { }

	internal static object[] GetPseudoCustomAttributes(ICustomAttributeProvider obj, Type attributeType) { }

	internal static CustomAttributeData[] GetPseudoCustomAttributesData(ICustomAttributeProvider obj, Type attributeType) { }

	private static CustomAttributeData[] GetPseudoCustomAttributesData(Type type) { }

	internal static bool IsDefined(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	internal static bool IsDefinedInternal(ICustomAttributeProvider obj, Type AttributeType) { }

	private static bool IsUserCattrProvider(object obj) { }

	private static AttributeUsageAttribute RetrieveAttributeUsage(Type attributeType) { }

	private static AttributeUsageAttribute RetrieveAttributeUsageNoCache(Type attributeType) { }

}

