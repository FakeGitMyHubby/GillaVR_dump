namespace System.Runtime.Serialization;

internal sealed class ClassDataContract : DataContract
{
	private class ClassDataContractCriticalHelper : DataContractCriticalHelper
	{
		internal struct Member
		{
			internal DataMember member; //Field offset: 0x0
			internal string ns; //Field offset: 0x8
			internal int baseTypeIndex; //Field offset: 0x10

			internal Member(DataMember member, string ns, int baseTypeIndex) { }

		}

		private class XmlWrappedWriter : XmlDictionaryWriter
		{
			private XmlWriter writer; //Field offset: 0x18
			private int depth; //Field offset: 0x20
			private int prefix; //Field offset: 0x24

			public override WriteState WriteState
			{
				 get { } //Length: 32
			}

			public override string XmlLang
			{
				 get { } //Length: 32
			}

			public override XmlSpace XmlSpace
			{
				 get { } //Length: 32
			}

			public XmlWrappedWriter(XmlWriter writer) { }

			public override void Close() { }

			public override void Flush() { }

			public override WriteState get_WriteState() { }

			public override string get_XmlLang() { }

			public override XmlSpace get_XmlSpace() { }

			public override string LookupPrefix(string namespaceUri) { }

			public override void WriteAttributes(XmlReader reader, bool defattr) { }

			public override void WriteBase64(byte[] buffer, int index, int count) { }

			public override void WriteBinHex(byte[] buffer, int index, int count) { }

			public override void WriteCData(string text) { }

			public override void WriteCharEntity(char ch) { }

			public override void WriteChars(char[] buffer, int index, int count) { }

			public override void WriteComment(string text) { }

			public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

			public override void WriteEndAttribute() { }

			public override void WriteEndDocument() { }

			public override void WriteEndElement() { }

			public override void WriteEntityRef(string name) { }

			public override void WriteFullEndElement() { }

			public override void WriteNode(XmlReader reader, bool defattr) { }

			public override void WriteProcessingInstruction(string name, string text) { }

			public override void WriteQualifiedName(string localName, string namespaceUri) { }

			public override void WriteRaw(string data) { }

			public override void WriteRaw(char[] buffer, int index, int count) { }

			public override void WriteStartAttribute(string prefix, string localName, string namespaceUri) { }

			public override void WriteStartDocument() { }

			public override void WriteStartDocument(bool standalone) { }

			public override void WriteStartElement(string prefix, string localName, string namespaceUri) { }

			public override void WriteString(string text) { }

			public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

			public override void WriteValue(object value) { }

			public override void WriteValue(bool value) { }

			public override void WriteValue(DateTime value) { }

			public override void WriteValue(double value) { }

			public override void WriteValue(int value) { }

			public override void WriteValue(long value) { }

			public override void WriteValue(string value) { }

			public override void WriteWhitespace(string whitespace) { }

			public override void WriteXmlnsAttribute(string prefix, string namespaceUri) { }

		}

		private static Type[] serInfoCtorArgs; //Field offset: 0x0
		private ClassDataContract baseContract; //Field offset: 0x48
		private List<DataMember> members; //Field offset: 0x50
		private MethodInfo onSerializing; //Field offset: 0x58
		private MethodInfo onSerialized; //Field offset: 0x60
		private MethodInfo onDeserializing; //Field offset: 0x68
		private MethodInfo onDeserialized; //Field offset: 0x70
		private MethodInfo extensionDataSetMethod; //Field offset: 0x78
		private Dictionary<XmlQualifiedName, DataContract> knownDataContracts; //Field offset: 0x80
		private string serializationExceptionMessage; //Field offset: 0x88
		private bool isISerializable; //Field offset: 0x90
		private bool isKnownTypeAttributeChecked; //Field offset: 0x91
		private bool isMethodChecked; //Field offset: 0x92
		private bool hasExtensionData; //Field offset: 0x93
		private bool isNonAttributedType; //Field offset: 0x94
		private bool hasDataContract; //Field offset: 0x95
		private XmlDictionaryString[] childElementNamespaces; //Field offset: 0x98
		private XmlFormatClassReaderDelegate xmlFormatReaderDelegate; //Field offset: 0xA0
		private XmlFormatClassWriterDelegate xmlFormatWriterDelegate; //Field offset: 0xA8
		public XmlDictionaryString[] ContractNamespaces; //Field offset: 0xB0
		public XmlDictionaryString[] MemberNames; //Field offset: 0xB8
		public XmlDictionaryString[] MemberNamespaces; //Field offset: 0xC0

		internal ClassDataContract BaseContract
		{
			 get { } //Length: 8
			 set { } //Length: 496
		}

		public XmlDictionaryString[] ChildElementNamespaces
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal string DeserializationExceptionMessage
		{
			 get { } //Length: 212
		}

		internal MethodInfo ExtensionDataSetMethod
		{
			 get { } //Length: 24
		}

		internal bool HasDataContract
		{
			 get { } //Length: 8
		}

		internal bool HasExtensionData
		{
			 get { } //Length: 8
		}

		internal override bool IsISerializable
		{
			 get { } //Length: 8
		}

		internal bool IsNonAttributedType
		{
			 get { } //Length: 8
		}

		internal override Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
		{
			 get { } //Length: 340
		}

		internal List<DataMember> Members
		{
			 get { } //Length: 8
		}

		internal MethodInfo OnDeserialized
		{
			 get { } //Length: 24
		}

		internal MethodInfo OnDeserializing
		{
			 get { } //Length: 24
		}

		internal MethodInfo OnSerialized
		{
			 get { } //Length: 24
		}

		internal MethodInfo OnSerializing
		{
			 get { } //Length: 24
		}

		internal string SerializationExceptionMessage
		{
			 get { } //Length: 8
		}

		private static Type[] SerInfoCtorArgs
		{
			 get { } //Length: 380
		}

		internal XmlFormatClassReaderDelegate XmlFormatReaderDelegate
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal XmlFormatClassWriterDelegate XmlFormatWriterDelegate
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal ClassDataContractCriticalHelper(Type type) { }

		internal ClassDataContractCriticalHelper(Type type, XmlDictionaryString ns, string[] memberNames) { }

		private void EnsureIsReferenceImported(Type type) { }

		internal void EnsureMethodsImported() { }

		internal ClassDataContract get_BaseContract() { }

		public XmlDictionaryString[] get_ChildElementNamespaces() { }

		internal string get_DeserializationExceptionMessage() { }

		internal MethodInfo get_ExtensionDataSetMethod() { }

		internal bool get_HasDataContract() { }

		internal bool get_HasExtensionData() { }

		internal override bool get_IsISerializable() { }

		internal bool get_IsNonAttributedType() { }

		internal override Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

		internal List<DataMember> get_Members() { }

		internal MethodInfo get_OnDeserialized() { }

		internal MethodInfo get_OnDeserializing() { }

		internal MethodInfo get_OnSerialized() { }

		internal MethodInfo get_OnSerializing() { }

		internal string get_SerializationExceptionMessage() { }

		private static Type[] get_SerInfoCtorArgs() { }

		internal XmlFormatClassReaderDelegate get_XmlFormatReaderDelegate() { }

		internal XmlFormatClassWriterDelegate get_XmlFormatWriterDelegate() { }

		internal ConstructorInfo GetISerializableConstructor() { }

		internal ConstructorInfo GetNonAttributedTypeConstructor() { }

		private XmlQualifiedName GetStableNameAndSetHasDataContract(Type type) { }

		private void ImportDataMembers() { }

		private static bool IsMethodOverriding(MethodInfo method) { }

		private static bool IsValidCallback(MethodInfo method, ParameterInfo[] parameters, Type attributeType, MethodInfo currentCallback, ref Type prevAttributeType) { }

		private bool IsValidExtensionDataSetMethod(MethodInfo method, ParameterInfo[] parameters) { }

		internal void set_BaseContract(ClassDataContract value) { }

		public void set_ChildElementNamespaces(XmlDictionaryString[] value) { }

		internal void set_XmlFormatReaderDelegate(XmlFormatClassReaderDelegate value) { }

		internal void set_XmlFormatWriterDelegate(XmlFormatClassWriterDelegate value) { }

		private bool SetIfGetOnlyCollection(DataMember memberContract, bool skipIfReadOnlyContract) { }

		private void SetIfMembersHaveConflict(List<DataMember> members) { }

		private void SetIsNonAttributedType(Type type) { }

	}

	internal class DataMemberConflictComparer : List<LinkedPlatformAccountModel>
	{
		internal static DataMemberConflictComparer Singleton; //Field offset: 0x0

		private static DataMemberConflictComparer() { }

		public DataMemberConflictComparer() { }

		public int Compare(Member x, Member y) { }

	}

	public XmlDictionaryString[] ContractNamespaces; //Field offset: 0x28
	public XmlDictionaryString[] MemberNames; //Field offset: 0x30
	public XmlDictionaryString[] MemberNamespaces; //Field offset: 0x38
	private XmlDictionaryString[] childElementNamespaces; //Field offset: 0x40
	private ClassDataContractCriticalHelper helper; //Field offset: 0x48

	internal ClassDataContract BaseContract
	{
		 get { } //Length: 24
	}

	public XmlDictionaryString[] ChildElementNamespaces
	{
		 get { } //Length: 368
	}

	internal string DeserializationExceptionMessage
	{
		 get { } //Length: 24
	}

	internal MethodInfo ExtensionDataSetMethod
	{
		 get { } //Length: 24
	}

	internal bool HasExtensionData
	{
		 get { } //Length: 24
	}

	internal override bool IsISerializable
	{
		 get { } //Length: 28
	}

	internal bool IsNonAttributedType
	{
		 get { } //Length: 24
	}

	internal bool IsReadOnlyContract
	{
		 get { } //Length: 40
	}

	internal override Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
	{
		 get { } //Length: 28
	}

	internal List<DataMember> Members
	{
		 get { } //Length: 24
	}

	internal MethodInfo OnDeserialized
	{
		 get { } //Length: 24
	}

	internal MethodInfo OnDeserializing
	{
		 get { } //Length: 24
	}

	internal MethodInfo OnSerialized
	{
		 get { } //Length: 24
	}

	internal MethodInfo OnSerializing
	{
		 get { } //Length: 24
	}

	internal string SerializationExceptionMessage
	{
		 get { } //Length: 24
	}

	internal XmlFormatClassReaderDelegate XmlFormatReaderDelegate
	{
		 get { } //Length: 476
	}

	internal XmlFormatClassWriterDelegate XmlFormatWriterDelegate
	{
		 get { } //Length: 420
	}

	internal ClassDataContract(Type type) { }

	private ClassDataContract(Type type, XmlDictionaryString ns, string[] memberNames) { }

	internal static void CheckAndAddMember(List<DataMember> members, DataMember memberContract, Dictionary<string, DataMember> memberNamesTable) { }

	private XmlDictionaryString[] CreateChildElementNamespaces() { }

	internal static ClassDataContract CreateClassDataContractForKeyValue(Type type, XmlDictionaryString ns, string[] memberNames) { }

	internal override bool Equals(object other, Dictionary<DataContractPairKey, object> checkedContracts) { }

	internal ClassDataContract get_BaseContract() { }

	public XmlDictionaryString[] get_ChildElementNamespaces() { }

	internal string get_DeserializationExceptionMessage() { }

	internal MethodInfo get_ExtensionDataSetMethod() { }

	internal bool get_HasExtensionData() { }

	internal override bool get_IsISerializable() { }

	internal bool get_IsNonAttributedType() { }

	internal bool get_IsReadOnlyContract() { }

	internal override Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

	internal List<DataMember> get_Members() { }

	internal MethodInfo get_OnDeserialized() { }

	internal MethodInfo get_OnDeserializing() { }

	internal MethodInfo get_OnSerialized() { }

	internal MethodInfo get_OnSerializing() { }

	internal string get_SerializationExceptionMessage() { }

	internal XmlFormatClassReaderDelegate get_XmlFormatReaderDelegate() { }

	internal XmlFormatClassWriterDelegate get_XmlFormatWriterDelegate() { }

	internal static XmlDictionaryString GetChildNamespaceToDeclare(DataContract dataContract, Type childType, XmlDictionary dictionary) { }

	public override int GetHashCode() { }

	internal ConstructorInfo GetISerializableConstructor() { }

	internal ConstructorInfo GetNonAttributedTypeConstructor() { }

	private void InitClassDataContract() { }

	private bool IsEveryDataMemberOptional(IEnumerable<DataMember> dataMembers) { }

	internal static bool IsNonAttributedTypeValidForSerialization(Type type) { }

	public override object ReadXmlValue(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context) { }

	public override void WriteXmlValue(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context) { }

}

