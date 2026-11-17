namespace System.Runtime.Serialization;

internal class XmlObjectSerializerReadContextComplex : XmlObjectSerializerReadContext
{
	private class CriticalHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public ClassDataContract classContract; //Field offset: 0x10

			public <>c__DisplayClass0_0() { }

			internal void <GenerateClassWriter>b__0(XmlWriterDelegator xw, object obj, XmlObjectSerializerWriteContext ctx, ClassDataContract ctr) { }

		}

		private class CriticalHelper
		{
			[CompilerGenerated]
			private sealed class <>c__DisplayClass0_0
			{
				public ClassDataContract classContract; //Field offset: 0x10

				public <>c__DisplayClass0_0() { }

				internal object <GenerateClassReader>b__0(XmlReaderDelegator xr, XmlObjectSerializerReadContext ctx, XmlDictionaryString[] memberNames, XmlDictionaryString[] memberNamespaces) { }

			}

			[CompilerGenerated]
			private sealed class <>c__DisplayClass1_0
			{
				public CollectionDataContract collectionContract; //Field offset: 0x10

				public <>c__DisplayClass1_0() { }

				internal object <GenerateCollectionReader>b__0(XmlReaderDelegator xr, XmlObjectSerializerReadContext ctx, XmlDictionaryString inm, XmlDictionaryString ins, CollectionDataContract cc) { }

			}

			private class XmlDataContractCriticalHelper : DataContractCriticalHelper
			{
				private Dictionary<XmlQualifiedName, DataContract> knownDataContracts; //Field offset: 0x48
				private bool isKnownTypeAttributeChecked; //Field offset: 0x50
				private XmlDictionaryString topLevelElementName; //Field offset: 0x58
				private XmlDictionaryString topLevelElementNamespace; //Field offset: 0x60
				private bool isTopLevelElementNullable; //Field offset: 0x68
				private XmlSchemaType xsdType; //Field offset: 0x70
				private bool hasRoot; //Field offset: 0x78
				private CreateXmlSerializableDelegate createXmlSerializable; //Field offset: 0x80

				internal CreateXmlSerializableDelegate CreateXmlSerializableDelegate
				{
					 get { } //Length: 8
					 set { } //Length: 8
				}

				internal override bool HasRoot
				{
					 get { } //Length: 8
					 set { } //Length: 8
				}

				internal bool IsAnonymous
				{
					 get { } //Length: 16
				}

				internal override Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
				{
					 get { } //Length: 344
				}

				internal override XmlDictionaryString TopLevelElementName
				{
					 get { } //Length: 8
				}

				internal override XmlDictionaryString TopLevelElementNamespace
				{
					 get { } //Length: 8
				}

				internal XmlSchemaType XsdType
				{
					 set { } //Length: 8
				}

				internal XmlDataContractCriticalHelper(Type type) { }

				internal CreateXmlSerializableDelegate get_CreateXmlSerializableDelegate() { }

				internal override bool get_HasRoot() { }

				internal bool get_IsAnonymous() { }

				internal override Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

				internal override XmlDictionaryString get_TopLevelElementName() { }

				internal override XmlDictionaryString get_TopLevelElementNamespace() { }

				internal void set_CreateXmlSerializableDelegate(CreateXmlSerializableDelegate value) { }

				internal override void set_HasRoot(bool value) { }

				internal void set_XsdType(XmlSchemaType value) { }

			}


			public CriticalHelper() { }

			internal XmlFormatClassReaderDelegate GenerateClassReader(ClassDataContract classContract) { }

			internal XmlFormatCollectionReaderDelegate GenerateCollectionReader(CollectionDataContract collectionContract) { }

			internal XmlFormatGetOnlyCollectionReaderDelegate GenerateGetOnlyCollectionReader(CollectionDataContract collectionContract) { }

		}


		public CriticalHelper() { }

		internal XmlFormatClassWriterDelegate GenerateClassWriter(ClassDataContract classContract) { }

		internal XmlFormatCollectionWriterDelegate GenerateCollectionWriter(CollectionDataContract collectionContract) { }

	}

	private sealed class TopLevelAssemblyTypeResolver
	{
		private Assembly topLevelAssembly; //Field offset: 0x10

		public TopLevelAssemblyTypeResolver(Assembly topLevelAssembly) { }

		public Type ResolveType(Assembly assembly, string simpleTypeName, bool ignoreCase) { }

	}

	private class XmlObjectDataContractTypeInfo
	{
		private Assembly assembly; //Field offset: 0x10
		private Type type; //Field offset: 0x18

		public Assembly Assembly
		{
			 get { } //Length: 8
		}

		public Type Type
		{
			 get { } //Length: 8
		}

		public XmlObjectDataContractTypeInfo(Assembly assembly, Type type) { }

		public Assembly get_Assembly() { }

		public Type get_Type() { }

	}

	private static Hashtable dataContractTypeCache; //Field offset: 0x0
	private bool preserveObjectReferences; //Field offset: 0xB1
	protected IDataContractSurrogate dataContractSurrogate; //Field offset: 0xB8
	private SerializationMode mode; //Field offset: 0xC0
	private SerializationBinder binder; //Field offset: 0xC8
	private ISurrogateSelector surrogateSelector; //Field offset: 0xD0
	private FormatterAssemblyStyle assemblyFormat; //Field offset: 0xD8
	private Hashtable surrogateDataContracts; //Field offset: 0xE0

	internal override SerializationMode Mode
	{
		 get { } //Length: 8
	}

	private static XmlObjectSerializerReadContextComplex() { }

	internal XmlObjectSerializerReadContextComplex(DataContractSerializer serializer, DataContract rootTypeDataContract, DataContractResolver dataContractResolver) { }

	internal override void CheckIfTypeSerializable(Type memberType, bool isMemberTypeSerializable) { }

	private bool CheckIfTypeSerializableForSharedTypeMode(Type memberType) { }

	private static void CheckTypeForwardedTo(Assembly sourceAssembly, Assembly destinationAssembly, Type resolvedType) { }

	internal override SerializationMode get_Mode() { }

	internal override int GetArraySize() { }

	internal override DataContract GetDataContract(int id, RuntimeTypeHandle typeHandle) { }

	internal override DataContract GetDataContract(RuntimeTypeHandle typeHandle, Type type) { }

	internal override Type GetSurrogatedType(Type type) { }

	public override object InternalDeserialize(XmlReaderDelegator xmlReader, int declaredTypeID, RuntimeTypeHandle declaredTypeHandle, string name, string ns) { }

	internal override object InternalDeserialize(XmlReaderDelegator xmlReader, Type declaredType, string name, string ns) { }

	internal override object InternalDeserialize(XmlReaderDelegator xmlReader, Type declaredType, DataContract dataContract, string name, string ns) { }

	private object InternalDeserializeInSharedTypeMode(XmlReaderDelegator xmlReader, int declaredTypeID, Type declaredType, string name, string ns) { }

	private object InternalDeserializeWithSurrogate(XmlReaderDelegator xmlReader, Type declaredType, DataContract surrogateDataContract, string name, string ns) { }

	protected override DataContract ResolveDataContractFromTypeName() { }

	private DataContract ResolveDataContractInSharedTypeMode(string assemblyName, string typeName, out Assembly assembly, out Type type) { }

	private Type ResolveDataContractTypeInSharedTypeMode(string assemblyName, string typeName, out Assembly assembly) { }

	private static Assembly ResolveSimpleAssemblyName(AssemblyName assemblyName) { }

	private static Assembly ResolveSimpleAssemblyName(string assemblyName) { }

}

