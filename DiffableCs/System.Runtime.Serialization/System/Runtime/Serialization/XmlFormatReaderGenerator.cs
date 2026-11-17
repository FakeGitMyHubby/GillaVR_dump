namespace System.Runtime.Serialization;

internal sealed class XmlFormatReaderGenerator
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public CollectionDataContract collectionContract; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal void <GenerateGetOnlyCollectionReader>b__0(XmlReaderDelegator xr, XmlObjectSerializerReadContext ctx, XmlDictionaryString inm, XmlDictionaryString ins, CollectionDataContract cc) { }

	}

	private CriticalHelper helper; //Field offset: 0x10

	public XmlFormatReaderGenerator() { }

	public XmlFormatClassReaderDelegate GenerateClassReader(ClassDataContract classContract) { }

	public XmlFormatCollectionReaderDelegate GenerateCollectionReader(CollectionDataContract collectionContract) { }

	public XmlFormatGetOnlyCollectionReaderDelegate GenerateGetOnlyCollectionReader(CollectionDataContract collectionContract) { }

	internal static object UnsafeGetUninitializedObject(int id) { }

}

