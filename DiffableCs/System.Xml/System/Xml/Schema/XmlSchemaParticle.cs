namespace System.Xml.Schema;

public abstract class XmlSchemaParticle : XmlSchemaAnnotated
{
	[Flags]
	private enum Occurs : int
	{
		None = null,
		Min = null,
		Max = null,
	}

	internal class XSODictionaryEnumerator : XSOEnumerator, T, Action<DeleteToxModResponse>
	{

		public DictionaryEntry Entry
		{
			 get { } //Length: 324
		}

		public object Key
		{
			 get { } //Length: 296
		}

		public object Value
		{
			 get { } //Length: 296
		}

		internal XSODictionaryEnumerator(List<XmlSchemaObjectEntry> entries, int size, EnumeratorType enumType) { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

	}

	internal static readonly XmlSchemaParticle Empty; //Field offset: 0x0
	private decimal minOccurs; //Field offset: 0x50
	private decimal maxOccurs; //Field offset: 0x60
	private Occurs flags; //Field offset: 0x70

	internal virtual bool IsEmpty
	{
		 get { } //Length: 108
	}

	[XmlIgnore]
	public decimal MaxOccurs
	{
		 get { } //Length: 12
		 set { } //Length: 356
	}

	[XmlAttribute("maxOccurs")]
	public string MaxOccursString
	{
		 get { } //Length: 292
		 set { } //Length: 556
	}

	[XmlIgnore]
	public decimal MinOccurs
	{
		 get { } //Length: 12
		 set { } //Length: 300
	}

	[XmlAttribute("minOccurs")]
	public string MinOccursString
	{
		 get { } //Length: 120
		 set { } //Length: 340
	}

	internal virtual string NameString
	{
		 get { } //Length: 24
	}

	private static XmlSchemaParticle() { }

	protected XmlSchemaParticle() { }

	internal virtual bool get_IsEmpty() { }

	public decimal get_MaxOccurs() { }

	public string get_MaxOccursString() { }

	public decimal get_MinOccurs() { }

	public string get_MinOccursString() { }

	internal virtual string get_NameString() { }

	internal XmlQualifiedName GetQualifiedName() { }

	public void set_MaxOccurs(decimal value) { }

	public void set_MaxOccursString(string value) { }

	public void set_MinOccurs(decimal value) { }

	public void set_MinOccursString(string value) { }

}

