namespace System.Runtime.Serialization;

internal abstract class DataContract
{
	public class GenericDictionaryEnumerator`2 : Func<Translate, Translate, bool>, T, Func<Type, Type[], Type>
	{
		private IEnumerator<KeyValuePair<K, V>> enumerator; //Field offset: 0x0

		public KeyValue<K, V> Current
		{
			 get { } //Length: 684
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		public void Dispose() { }

		public KeyValue<K, V> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private XmlDictionaryString name; //Field offset: 0x10
	private XmlDictionaryString ns; //Field offset: 0x18
	private DataContractCriticalHelper helper; //Field offset: 0x20

	internal virtual bool CanContainReferences
	{
		 get { } //Length: 8
	}

	internal virtual bool HasRoot
	{
		 get { } //Length: 8
	}

	protected DataContractCriticalHelper Helper
	{
		 get { } //Length: 8
	}

	internal virtual bool IsBuiltInDataContract
	{
		 get { } //Length: 28
	}

	internal virtual bool IsISerializable
	{
		 get { } //Length: 28
	}

	internal virtual bool IsPrimitive
	{
		 get { } //Length: 8
	}

	internal bool IsReference
	{
		 get { } //Length: 24
	}

	internal bool IsValueType
	{
		 get { } //Length: 24
	}

	internal virtual Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
	{
		 get { } //Length: 28
	}

	internal XmlDictionaryString Name
	{
		 get { } //Length: 8
	}

	public virtual XmlDictionaryString Namespace
	{
		 get { } //Length: 8
	}

	internal Type OriginalUnderlyingType
	{
		 get { } //Length: 20
	}

	internal XmlQualifiedName StableName
	{
		 get { } //Length: 24
	}

	internal virtual XmlDictionaryString TopLevelElementName
	{
		 get { } //Length: 28
	}

	internal virtual XmlDictionaryString TopLevelElementNamespace
	{
		 get { } //Length: 28
	}

	internal Type TypeForInitialization
	{
		 get { } //Length: 24
	}

	internal Type UnderlyingType
	{
		 get { } //Length: 24
	}

	protected DataContract(DataContractCriticalHelper helper) { }

	[SecurityTreatAsSafe]
	internal static void CheckAndAdd(Type type, Dictionary<Type, Type> typesChecked, ref Dictionary<XmlQualifiedName, DataContract> nameToDataContractTable) { }

	private static void CheckExplicitDataContractNamespaceUri(string dataContractNs, Type type) { }

	internal static XmlQualifiedName CreateQualifiedName(string localName, string ns) { }

	internal static string EncodeLocalName(string localName) { }

	public sealed override bool Equals(object other) { }

	internal virtual bool Equals(object other, Dictionary<DataContractPairKey, object> checkedContracts) { }

	private static string ExpandGenericParameters(string format, Type type) { }

	internal static string ExpandGenericParameters(string format, IGenericNameProvider genericNameProvider) { }

	internal virtual bool get_CanContainReferences() { }

	internal virtual bool get_HasRoot() { }

	protected DataContractCriticalHelper get_Helper() { }

	internal virtual bool get_IsBuiltInDataContract() { }

	internal virtual bool get_IsISerializable() { }

	internal virtual bool get_IsPrimitive() { }

	internal bool get_IsReference() { }

	internal bool get_IsValueType() { }

	internal virtual Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

	internal XmlDictionaryString get_Name() { }

	public virtual XmlDictionaryString get_Namespace() { }

	internal Type get_OriginalUnderlyingType() { }

	internal XmlQualifiedName get_StableName() { }

	internal virtual XmlDictionaryString get_TopLevelElementName() { }

	internal virtual XmlDictionaryString get_TopLevelElementNamespace() { }

	internal Type get_TypeForInitialization() { }

	internal Type get_UnderlyingType() { }

	private static string GetArrayPrefix(ref Type itemType) { }

	public static DataContract GetBuiltInDataContract(string typeName) { }

	public static DataContract GetBuiltInDataContract(string name, string ns) { }

	public static DataContract GetBuiltInDataContract(Type type) { }

	internal static string GetClrAssemblyName(Type type, out bool hasTypeForwardedFrom) { }

	internal static void GetClrNameAndNamespace(string fullTypeName, out string localName, out string ns) { }

	internal static string GetClrTypeFullName(Type type) { }

	private static string GetClrTypeFullNameForArray(Type type) { }

	private static string GetClrTypeFullNameForNonArrayTypes(Type type) { }

	internal static string GetClrTypeFullNameUsingTypeForwardedFromAttribute(Type type) { }

	internal static XmlDictionaryString GetClrTypeString(string key) { }

	internal static string GetCollectionNamespace(string elementNs) { }

	private static XmlQualifiedName GetCollectionStableName(Type type, Type itemType, Dictionary<Type, object> previousCollectionTypes, out CollectionDataContractAttribute collectionContractAttribute) { }

	internal static XmlQualifiedName GetCollectionStableName(Type type, Type itemType, out CollectionDataContractAttribute collectionContractAttribute) { }

	internal static DataContract GetDataContract(int id, RuntimeTypeHandle typeHandle, SerializationMode mode) { }

	internal static DataContract GetDataContract(RuntimeTypeHandle typeHandle, Type type, SerializationMode mode) { }

	internal static DataContract GetDataContract(Type type) { }

	internal static DataContract GetDataContractForInitialization(int id) { }

	internal static IList<int> GetDataContractNameForGenericName(string typeName, StringBuilder localName) { }

	internal static DataContract GetDataContractSkipValidation(int id, RuntimeTypeHandle typeHandle, Type type) { }

	private static XmlQualifiedName GetDCTypeStableName(Type type, DataContractAttribute dataContractAttribute) { }

	private static string GetDefaultDataContractNamespace(Type type) { }

	private static string GetDefaultStableLocalName(Type type) { }

	internal static XmlQualifiedName GetDefaultStableName(Type type) { }

	internal static void GetDefaultStableName(string fullTypeName, out string localName, out string ns) { }

	private static void GetDefaultStableName(CodeTypeReference typeReference, out string localName, out string ns) { }

	internal static string GetDefaultStableNamespace(Type type) { }

	internal static string GetDefaultStableNamespace(string clrNs) { }

	internal static DataContract GetGetOnlyCollectionDataContract(int id, RuntimeTypeHandle typeHandle, Type type, SerializationMode mode) { }

	internal static DataContract GetGetOnlyCollectionDataContractSkipValidation(int id, RuntimeTypeHandle typeHandle, Type type) { }

	private static string GetGlobalDataContractNamespace(string clrNs, ICustomAttributeProvider customAttribuetProvider) { }

	public override int GetHashCode() { }

	internal static int GetId(RuntimeTypeHandle typeHandle) { }

	internal static int GetIdForInitialization(ClassDataContract classContract) { }

	internal static string GetNamespace(string key) { }

	private static string GetNamespacesDigest(string namespaces) { }

	private static XmlQualifiedName GetNonDCTypeStableName(Type type, Dictionary<Type, object> previousCollectionTypes) { }

	private static XmlQualifiedName GetStableName(Type type, Dictionary<Type, object> previousCollectionTypes, out bool hasDataContract) { }

	internal static XmlQualifiedName GetStableName(Type type, out bool hasDataContract) { }

	internal static XmlQualifiedName GetStableName(Type type) { }

	internal virtual DataContract GetValidContract() { }

	internal virtual DataContract GetValidContract(SerializationMode mode) { }

	private static void ImportKnownTypeAttributes(Type type, Dictionary<Type, Type> typesChecked, ref Dictionary<XmlQualifiedName, DataContract> knownDataContracts) { }

	internal static Dictionary<XmlQualifiedName, DataContract> ImportKnownTypeAttributes(Type type) { }

	private static bool IsAlpha(char ch) { }

	private static bool IsAsciiLocalName(string localName) { }

	internal static bool IsBuiltInNamespace(string ns) { }

	private static bool IsDigit(char ch) { }

	internal bool IsEqualOrChecked(object other, Dictionary<DataContractPairKey, object> checkedContracts) { }

	internal static bool IsTypeNullable(Type type) { }

	internal static bool IsTypeSerializable(Type type) { }

	private static bool IsTypeSerializable(Type type, Dictionary<Type, object> previousCollectionTypes) { }

	internal virtual bool IsValidContract(SerializationMode mode) { }

	internal static bool IsValidNCName(string name) { }

	private static void LoadKnownTypesFromConfig(Type type, Dictionary<Type, Type> typesChecked, ref Dictionary<XmlQualifiedName, DataContract> knownDataContracts) { }

	public virtual object ReadXmlValue(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context) { }

	internal static void ThrowInvalidDataContractException(string message, Type type) { }

	public static void ThrowTypeNotSerializable(Type type) { }

	private static bool TryGetBuiltInXmlAndArrayTypeStableName(Type type, Dictionary<Type, object> previousCollectionTypes, out XmlQualifiedName stableName) { }

	internal static bool TryGetDCAttribute(Type type, out DataContractAttribute dataContractAttribute) { }

	internal static Type UnwrapNullableType(Type type) { }

	internal static Type UnwrapRedundantNullableType(Type type) { }

	private static void ValidatePreviousCollectionTypes(Type collectionType, Type itemType, Dictionary<Type, object> previousCollectionTypes) { }

	internal virtual void WriteRootElement(XmlWriterDelegator writer, XmlDictionaryString name, XmlDictionaryString ns) { }

	public virtual void WriteXmlValue(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context) { }

}

