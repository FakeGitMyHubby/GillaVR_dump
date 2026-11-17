namespace System.Runtime.Serialization;

internal sealed class CollectionDataContract : DataContract
{
	private class CollectionDataContractCriticalHelper : DataContractCriticalHelper
	{
		private static Type[] _knownInterfaces; //Field offset: 0x0
		private Type itemType; //Field offset: 0x48
		private bool isItemTypeNullable; //Field offset: 0x50
		private CollectionKind kind; //Field offset: 0x51
		private readonly MethodInfo getEnumeratorMethod; //Field offset: 0x58
		private readonly MethodInfo addMethod; //Field offset: 0x60
		private readonly ConstructorInfo constructor; //Field offset: 0x68
		private readonly string serializationExceptionMessage; //Field offset: 0x70
		private readonly string deserializationExceptionMessage; //Field offset: 0x78
		private DataContract itemContract; //Field offset: 0x80
		private DataContract sharedTypeContract; //Field offset: 0x88
		private Dictionary<XmlQualifiedName, DataContract> knownDataContracts; //Field offset: 0x90
		private bool isKnownTypeAttributeChecked; //Field offset: 0x98
		private string itemName; //Field offset: 0xA0
		private bool itemNameSetExplicit; //Field offset: 0xA8
		private XmlDictionaryString collectionItemName; //Field offset: 0xB0
		private string keyName; //Field offset: 0xB8
		private string valueName; //Field offset: 0xC0
		private XmlDictionaryString childElementNamespace; //Field offset: 0xC8
		private string invalidCollectionInSharedContractMessage; //Field offset: 0xD0
		private XmlFormatCollectionReaderDelegate xmlFormatReaderDelegate; //Field offset: 0xD8
		private XmlFormatGetOnlyCollectionReaderDelegate xmlFormatGetOnlyCollectionReaderDelegate; //Field offset: 0xE0
		private XmlFormatCollectionWriterDelegate xmlFormatWriterDelegate; //Field offset: 0xE8
		private bool isConstructorCheckRequired; //Field offset: 0xF0

		internal MethodInfo AddMethod
		{
			 get { } //Length: 8
		}

		public XmlDictionaryString ChildElementNamespace
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public XmlDictionaryString CollectionItemName
		{
			 get { } //Length: 8
		}

		internal ConstructorInfo Constructor
		{
			 get { } //Length: 8
		}

		public string DeserializationExceptionMessage
		{
			 get { } //Length: 8
		}

		internal MethodInfo GetEnumeratorMethod
		{
			 get { } //Length: 8
		}

		internal string InvalidCollectionInSharedContractMessage
		{
			 get { } //Length: 8
		}

		internal bool IsConstructorCheckRequired
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal bool IsDictionary
		{
			 get { } //Length: 16
		}

		internal bool IsItemTypeNullable
		{
			 get { } //Length: 8
		}

		internal DataContract ItemContract
		{
			 get { } //Length: 548
		}

		internal string ItemName
		{
			 get { } //Length: 8
		}

		internal Type ItemType
		{
			 get { } //Length: 8
		}

		internal string KeyName
		{
			 get { } //Length: 8
		}

		internal CollectionKind Kind
		{
			 get { } //Length: 8
		}

		internal override Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
		{
			 get { } //Length: 340
		}

		internal static Type[] KnownInterfaces
		{
			 get { } //Length: 724
		}

		public string SerializationExceptionMessage
		{
			 get { } //Length: 8
		}

		internal DataContract SharedTypeContract
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal string ValueName
		{
			 get { } //Length: 8
		}

		internal XmlFormatGetOnlyCollectionReaderDelegate XmlFormatGetOnlyCollectionReaderDelegate
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal XmlFormatCollectionReaderDelegate XmlFormatReaderDelegate
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal XmlFormatCollectionWriterDelegate XmlFormatWriterDelegate
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal CollectionDataContractCriticalHelper(Type type) { }

		internal CollectionDataContractCriticalHelper(Type type, DataContract itemContract) { }

		internal CollectionDataContractCriticalHelper(Type type, CollectionKind kind, Type itemType, MethodInfo getEnumeratorMethod, string serializationExceptionMessage, string deserializationExceptionMessage) { }

		internal CollectionDataContractCriticalHelper(Type type, CollectionKind kind, Type itemType, MethodInfo getEnumeratorMethod, MethodInfo addMethod, ConstructorInfo constructor) { }

		internal CollectionDataContractCriticalHelper(Type type, CollectionKind kind, Type itemType, MethodInfo getEnumeratorMethod, MethodInfo addMethod, ConstructorInfo constructor, bool isConstructorCheckRequired) { }

		internal CollectionDataContractCriticalHelper(Type type, string invalidCollectionInSharedContractMessage) { }

		internal MethodInfo get_AddMethod() { }

		public XmlDictionaryString get_ChildElementNamespace() { }

		public XmlDictionaryString get_CollectionItemName() { }

		internal ConstructorInfo get_Constructor() { }

		public string get_DeserializationExceptionMessage() { }

		internal MethodInfo get_GetEnumeratorMethod() { }

		internal string get_InvalidCollectionInSharedContractMessage() { }

		internal bool get_IsConstructorCheckRequired() { }

		internal bool get_IsDictionary() { }

		internal bool get_IsItemTypeNullable() { }

		internal DataContract get_ItemContract() { }

		internal string get_ItemName() { }

		internal Type get_ItemType() { }

		internal string get_KeyName() { }

		internal CollectionKind get_Kind() { }

		internal override Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

		internal static Type[] get_KnownInterfaces() { }

		public string get_SerializationExceptionMessage() { }

		internal DataContract get_SharedTypeContract() { }

		internal string get_ValueName() { }

		internal XmlFormatGetOnlyCollectionReaderDelegate get_XmlFormatGetOnlyCollectionReaderDelegate() { }

		internal XmlFormatCollectionReaderDelegate get_XmlFormatReaderDelegate() { }

		internal XmlFormatCollectionWriterDelegate get_XmlFormatWriterDelegate() { }

		private void Init(CollectionKind kind, Type itemType, CollectionDataContractAttribute collectionContractAttribute) { }

		public void set_ChildElementNamespace(XmlDictionaryString value) { }

		internal void set_IsConstructorCheckRequired(bool value) { }

		internal void set_SharedTypeContract(DataContract value) { }

		internal void set_XmlFormatGetOnlyCollectionReaderDelegate(XmlFormatGetOnlyCollectionReaderDelegate value) { }

		internal void set_XmlFormatReaderDelegate(XmlFormatCollectionReaderDelegate value) { }

		internal void set_XmlFormatWriterDelegate(XmlFormatCollectionWriterDelegate value) { }

	}

	internal class DataMemberComparer : Func<TextShadow, TextShadow, bool>
	{
		internal static DataMemberComparer Singleton; //Field offset: 0x0

		private static DataMemberComparer() { }

		public DataMemberComparer() { }

		public int Compare(DataMember x, DataMember y) { }

	}

	public class DictionaryEnumerator : T, Func<TransformOrigin, TransformOrigin, bool>, T
	{
		private IDictionaryEnumerator enumerator; //Field offset: 0x10

		public KeyValue<object, object> Current
		{
			 get { } //Length: 332
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 100
		}

		public DictionaryEnumerator(IDictionaryEnumerator enumerator) { }

		public void Dispose() { }

		public KeyValue<object, object> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private XmlDictionaryString collectionItemName; //Field offset: 0x28
	private XmlDictionaryString childElementNamespace; //Field offset: 0x30
	private DataContract itemContract; //Field offset: 0x38
	private CollectionDataContractCriticalHelper helper; //Field offset: 0x40

	internal MethodInfo AddMethod
	{
		 get { } //Length: 24
	}

	public XmlDictionaryString ChildElementNamespace
	{
		 get { } //Length: 464
	}

	public XmlDictionaryString CollectionItemName
	{
		 get { } //Length: 8
	}

	internal ConstructorInfo Constructor
	{
		 get { } //Length: 24
	}

	internal string DeserializationExceptionMessage
	{
		 get { } //Length: 24
	}

	internal MethodInfo GetEnumeratorMethod
	{
		 get { } //Length: 24
	}

	internal string InvalidCollectionInSharedContractMessage
	{
		 get { } //Length: 24
	}

	internal bool IsConstructorCheckRequired
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	internal bool IsDictionary
	{
		 get { } //Length: 32
	}

	internal bool IsItemTypeNullable
	{
		 get { } //Length: 24
	}

	internal bool IsReadOnlyContract
	{
		 get { } //Length: 32
	}

	public DataContract ItemContract
	{
		 get { } //Length: 36
	}

	internal string ItemName
	{
		 get { } //Length: 24
	}

	internal Type ItemType
	{
		 get { } //Length: 24
	}

	internal string KeyName
	{
		 get { } //Length: 24
	}

	internal CollectionKind Kind
	{
		 get { } //Length: 24
	}

	internal override Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
	{
		 get { } //Length: 28
	}

	private static Type[] KnownInterfaces
	{
		 get { } //Length: 4
	}

	internal string SerializationExceptionMessage
	{
		 get { } //Length: 24
	}

	internal DataContract SharedTypeContract
	{
		 get { } //Length: 24
	}

	internal XmlFormatGetOnlyCollectionReaderDelegate XmlFormatGetOnlyCollectionReaderDelegate
	{
		 get { } //Length: 732
	}

	internal XmlFormatCollectionReaderDelegate XmlFormatReaderDelegate
	{
		 get { } //Length: 440
	}

	internal XmlFormatCollectionWriterDelegate XmlFormatWriterDelegate
	{
		 get { } //Length: 420
	}

	internal CollectionDataContract(Type type) { }

	internal CollectionDataContract(Type type, DataContract itemContract) { }

	private CollectionDataContract(Type type, CollectionKind kind, Type itemType, MethodInfo getEnumeratorMethod, string serializationExceptionMessage, string deserializationExceptionMessage) { }

	private CollectionDataContract(Type type, CollectionKind kind, Type itemType, MethodInfo getEnumeratorMethod, MethodInfo addMethod, ConstructorInfo constructor) { }

	private CollectionDataContract(Type type, CollectionKind kind, Type itemType, MethodInfo getEnumeratorMethod, MethodInfo addMethod, ConstructorInfo constructor, bool isConstructorCheckRequired) { }

	private CollectionDataContract(Type type, string invalidCollectionInSharedContractMessage) { }

	private void CheckConstructor() { }

	internal override bool Equals(object other, Dictionary<DataContractPairKey, object> checkedContracts) { }

	private static void FindCollectionMethodsOnInterface(Type type, Type interfaceType, ref MethodInfo addMethod, ref MethodInfo getEnumeratorMethod) { }

	internal MethodInfo get_AddMethod() { }

	public XmlDictionaryString get_ChildElementNamespace() { }

	public XmlDictionaryString get_CollectionItemName() { }

	internal ConstructorInfo get_Constructor() { }

	internal string get_DeserializationExceptionMessage() { }

	internal MethodInfo get_GetEnumeratorMethod() { }

	internal string get_InvalidCollectionInSharedContractMessage() { }

	internal bool get_IsConstructorCheckRequired() { }

	internal bool get_IsDictionary() { }

	internal bool get_IsItemTypeNullable() { }

	internal bool get_IsReadOnlyContract() { }

	public DataContract get_ItemContract() { }

	internal string get_ItemName() { }

	internal Type get_ItemType() { }

	internal string get_KeyName() { }

	internal CollectionKind get_Kind() { }

	internal override Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

	private static Type[] get_KnownInterfaces() { }

	internal string get_SerializationExceptionMessage() { }

	internal DataContract get_SharedTypeContract() { }

	internal XmlFormatGetOnlyCollectionReaderDelegate get_XmlFormatGetOnlyCollectionReaderDelegate() { }

	internal XmlFormatCollectionReaderDelegate get_XmlFormatReaderDelegate() { }

	internal XmlFormatCollectionWriterDelegate get_XmlFormatWriterDelegate() { }

	private static void GetCollectionMethods(Type type, Type interfaceType, Type[] addMethodTypeArray, bool addMethodOnInterface, out MethodInfo getEnumeratorMethod, out MethodInfo addMethod) { }

	public override int GetHashCode() { }

	private static string GetInvalidCollectionMessage(string message, string nestedMessage, string param) { }

	private static void GetReadOnlyCollectionExceptionMessages(Type type, bool hasCollectionDataContract, string message, string param, out string serializationExceptionMessage, out string deserializationExceptionMessage) { }

	private DataContract GetSharedTypeContract(Type type) { }

	internal static MethodInfo GetTargetMethodWithName(string name, Type type, Type interfaceType) { }

	internal override DataContract GetValidContract() { }

	internal override DataContract GetValidContract(SerializationMode mode) { }

	private static bool HandleIfInvalidCollection(Type type, bool tryCreate, bool hasCollectionDataContract, bool createContractWithException, string message, string param, ref DataContract dataContract) { }

	private void InitCollectionDataContract(DataContract sharedTypeContract) { }

	private static bool IsArraySegment(Type t) { }

	internal static bool IsCollection(Type type) { }

	internal static bool IsCollection(Type type, out Type itemType) { }

	internal static bool IsCollection(Type type, bool constructorRequired, bool skipIfReadOnlyContract) { }

	internal static bool IsCollectionDataContract(Type type) { }

	private static bool IsCollectionHelper(Type type, out Type itemType, bool constructorRequired, bool skipIfReadOnlyContract = null) { }

	internal static bool IsCollectionInterface(Type type) { }

	private static bool IsCollectionOrTryCreate(Type type, bool tryCreate, out DataContract dataContract, out Type itemType, bool constructorRequired, bool skipIfReadOnlyContract = null) { }

	private static bool IsKnownInterface(Type type) { }

	internal override bool IsValidContract(SerializationMode mode) { }

	public override object ReadXmlValue(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context) { }

	internal void set_IsConstructorCheckRequired(bool value) { }

	private void ThrowIfInvalid() { }

	internal static bool TryCreate(Type type, out DataContract dataContract) { }

	internal static bool TryCreateGetOnlyCollectionDataContract(Type type, out DataContract dataContract) { }

	public override void WriteXmlValue(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context) { }

}

