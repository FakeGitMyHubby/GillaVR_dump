namespace System.Xml;

public sealed class XmlDictionaryReaderQuotas
{
	private static XmlDictionaryReaderQuotas defaultQuota; //Field offset: 0x0
	private static XmlDictionaryReaderQuotas maxQuota; //Field offset: 0x8
	private bool readOnly; //Field offset: 0x10
	private int maxStringContentLength; //Field offset: 0x14
	private int maxArrayLength; //Field offset: 0x18
	private int maxDepth; //Field offset: 0x1C
	private int maxNameTableCharCount; //Field offset: 0x20
	private int maxBytesPerRead; //Field offset: 0x24
	private XmlDictionaryReaderQuotaTypes modifiedQuotas; //Field offset: 0x28

	public static XmlDictionaryReaderQuotas Max
	{
		 get { } //Length: 88
	}

	[DefaultValue(16384)]
	public int MaxArrayLength
	{
		 get { } //Length: 8
	}

	[DefaultValue(4096)]
	public int MaxBytesPerRead
	{
		 get { } //Length: 8
	}

	[DefaultValue(32)]
	public int MaxDepth
	{
		 get { } //Length: 8
	}

	[DefaultValue(16384)]
	public int MaxNameTableCharCount
	{
		 get { } //Length: 8
	}

	[DefaultValue(8192)]
	public int MaxStringContentLength
	{
		 get { } //Length: 8
	}

	private static XmlDictionaryReaderQuotas() { }

	public XmlDictionaryReaderQuotas() { }

	private XmlDictionaryReaderQuotas(int maxDepth, int maxStringContentLength, int maxArrayLength, int maxBytesPerRead, int maxNameTableCharCount, XmlDictionaryReaderQuotaTypes modifiedQuotas) { }

	public void CopyTo(XmlDictionaryReaderQuotas quotas) { }

	public static XmlDictionaryReaderQuotas get_Max() { }

	public int get_MaxArrayLength() { }

	public int get_MaxBytesPerRead() { }

	public int get_MaxDepth() { }

	public int get_MaxNameTableCharCount() { }

	public int get_MaxStringContentLength() { }

	internal void InternalCopyTo(XmlDictionaryReaderQuotas quotas) { }

	internal void MakeReadOnly() { }

}

