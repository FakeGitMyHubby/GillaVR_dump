namespace System.Runtime.Serialization;

internal class DataMember
{
	protected class DataContractCriticalHelper
	{
		private static Dictionary<TypeHandleRef, IntRef> typeToIDCache; //Field offset: 0x0
		private static DataContract[] dataContractCache; //Field offset: 0x8
		private static int dataContractID; //Field offset: 0x10
		private static Dictionary<Type, DataContract> typeToBuiltInContract; //Field offset: 0x18
		private static Dictionary<XmlQualifiedName, DataContract> nameToBuiltInContract; //Field offset: 0x20
		private static Dictionary<string, DataContract> typeNameToBuiltInContract; //Field offset: 0x28
		private static Dictionary<string, string> namespaces; //Field offset: 0x30
		private static Dictionary<string, XmlDictionaryString> clrTypeStrings; //Field offset: 0x38
		private static XmlDictionary clrTypeStringsDictionary; //Field offset: 0x40
		private static TypeHandleRef typeHandleRef; //Field offset: 0x48
		private static object cacheLock; //Field offset: 0x50
		private static object createDataContractLock; //Field offset: 0x58
		private static object initBuiltInContractsLock; //Field offset: 0x60
		private static object namespacesLock; //Field offset: 0x68
		private static object clrTypeStringsLock; //Field offset: 0x70
		private readonly Type underlyingType; //Field offset: 0x10
		private Type originalUnderlyingType; //Field offset: 0x18
		private bool isReference; //Field offset: 0x20
		private bool isValueType; //Field offset: 0x21
		private XmlQualifiedName stableName; //Field offset: 0x28
		private XmlDictionaryString name; //Field offset: 0x30
		private XmlDictionaryString ns; //Field offset: 0x38
		private Type typeForInitialization; //Field offset: 0x40

		internal virtual bool HasRoot
		{
			 get { } //Length: 8
			 set { } //Length: 4
		}

		internal virtual bool IsBuiltInDataContract
		{
			 get { } //Length: 8
		}

		internal virtual bool IsISerializable
		{
			 get { } //Length: 8
		}

		internal bool IsReference
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal bool IsValueType
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal virtual Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
		{
			 get { } //Length: 8
		}

		internal XmlDictionaryString Name
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public XmlDictionaryString Namespace
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal Type OriginalUnderlyingType
		{
			 get { } //Length: 164
		}

		internal XmlQualifiedName StableName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal virtual XmlDictionaryString TopLevelElementName
		{
			 get { } //Length: 8
		}

		internal virtual XmlDictionaryString TopLevelElementNamespace
		{
			 get { } //Length: 8
		}

		internal Type TypeForInitialization
		{
			 get { } //Length: 8
		}

		internal Type UnderlyingType
		{
			 get { } //Length: 8
		}

		private static DataContractCriticalHelper() { }

		internal DataContractCriticalHelper(Type type) { }

		private static void AssignDataContractToId(DataContract dataContract, int id) { }

		private static bool ContractMatches(DataContract contract, DataContract cachedContract) { }

		private static DataContract CreateDataContract(int id, RuntimeTypeHandle typeHandle, Type type) { }

		private static DataContract CreateGetOnlyCollectionDataContract(int id, RuntimeTypeHandle typeHandle, Type type) { }

		internal virtual bool get_HasRoot() { }

		internal virtual bool get_IsBuiltInDataContract() { }

		internal virtual bool get_IsISerializable() { }

		internal bool get_IsReference() { }

		internal bool get_IsValueType() { }

		internal virtual Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

		internal XmlDictionaryString get_Name() { }

		public XmlDictionaryString get_Namespace() { }

		internal Type get_OriginalUnderlyingType() { }

		internal XmlQualifiedName get_StableName() { }

		internal virtual XmlDictionaryString get_TopLevelElementName() { }

		internal virtual XmlDictionaryString get_TopLevelElementNamespace() { }

		internal Type get_TypeForInitialization() { }

		internal Type get_UnderlyingType() { }

		public static DataContract GetBuiltInDataContract(string typeName) { }

		public static DataContract GetBuiltInDataContract(string name, string ns) { }

		public static DataContract GetBuiltInDataContract(Type type) { }

		internal static XmlDictionaryString GetClrTypeString(string key) { }

		internal static Type GetDataContractAdapterType(Type type) { }

		private static RuntimeTypeHandle GetDataContractAdapterTypeHandle(RuntimeTypeHandle typeHandle) { }

		internal static DataContract GetDataContractForInitialization(int id) { }

		internal static Type GetDataContractOriginalType(Type type) { }

		internal static DataContract GetDataContractSkipValidation(int id, RuntimeTypeHandle typeHandle, Type type) { }

		internal static DataContract GetGetOnlyCollectionDataContractSkipValidation(int id, RuntimeTypeHandle typeHandle, Type type) { }

		internal static int GetId(RuntimeTypeHandle typeHandle) { }

		internal static int GetIdForInitialization(ClassDataContract classContract) { }

		internal static string GetNamespace(string key) { }

		private static IntRef GetNextId() { }

		internal virtual void set_HasRoot(bool value) { }

		internal void set_IsReference(bool value) { }

		internal void set_IsValueType(bool value) { }

		internal void set_Name(XmlDictionaryString value) { }

		public void set_Namespace(XmlDictionaryString value) { }

		internal void set_StableName(XmlQualifiedName value) { }

		internal void SetDataContractName(XmlDictionaryString name, XmlDictionaryString ns) { }

		internal void SetDataContractName(XmlQualifiedName stableName) { }

		private void SetTypeForInitialization(Type classType) { }

		internal static void ThrowInvalidDataContractException(string message, Type type) { }

		internal void ThrowInvalidDataContractException(string message) { }

		public static bool TryCreateBuiltInDataContract(Type type, out DataContract dataContract) { }

		public static bool TryCreateBuiltInDataContract(string name, string ns, out DataContract dataContract) { }

	}

	private CriticalHelper helper; //Field offset: 0x10

	internal DataMember ConflictingMember
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	internal bool EmitDefaultValue
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	internal bool HasConflictingNameAndType
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	internal bool IsGetOnlyCollection
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	internal bool IsNullable
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	internal bool IsRequired
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	internal MemberInfo MemberInfo
	{
		 get { } //Length: 24
	}

	internal Type MemberType
	{
		 get { } //Length: 20
	}

	internal DataContract MemberTypeContract
	{
		 get { } //Length: 20
	}

	internal string Name
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	internal int Order
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	internal DataMember(MemberInfo memberInfo) { }

	internal bool Equals(object other, Dictionary<DataContractPairKey, object> checkedContracts) { }

	internal DataMember get_ConflictingMember() { }

	internal bool get_EmitDefaultValue() { }

	internal bool get_HasConflictingNameAndType() { }

	internal bool get_IsGetOnlyCollection() { }

	internal bool get_IsNullable() { }

	internal bool get_IsRequired() { }

	internal MemberInfo get_MemberInfo() { }

	internal Type get_MemberType() { }

	internal DataContract get_MemberTypeContract() { }

	internal string get_Name() { }

	internal int get_Order() { }

	public override int GetHashCode() { }

	internal void set_ConflictingMember(DataMember value) { }

	internal void set_EmitDefaultValue(bool value) { }

	internal void set_HasConflictingNameAndType(bool value) { }

	internal void set_IsGetOnlyCollection(bool value) { }

	internal void set_IsNullable(bool value) { }

	internal void set_IsRequired(bool value) { }

	internal void set_Name(string value) { }

	internal void set_Order(int value) { }

}

