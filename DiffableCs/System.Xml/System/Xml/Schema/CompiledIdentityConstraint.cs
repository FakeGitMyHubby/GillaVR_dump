namespace System.Xml.Schema;

internal class CompiledIdentityConstraint
{
	public class EnumMapMember
	{
		private readonly string _xmlName; //Field offset: 0x10
		private readonly string _enumName; //Field offset: 0x18
		private readonly long _value; //Field offset: 0x20

		public string EnumName
		{
			 get { } //Length: 8
		}

		public long Value
		{
			 get { } //Length: 8
		}

		public string XmlName
		{
			 get { } //Length: 8
		}

		public EnumMapMember(string xmlName, string enumName, long value) { }

		public string get_EnumName() { }

		public long get_Value() { }

		public string get_XmlName() { }

	}

	public static readonly CompiledIdentityConstraint Empty; //Field offset: 0x0
	internal XmlQualifiedName name; //Field offset: 0x10
	private ConstraintRole role; //Field offset: 0x18
	private Asttree selector; //Field offset: 0x20
	private Asttree[] fields; //Field offset: 0x28
	internal XmlQualifiedName refer; //Field offset: 0x30

	public Asttree[] Fields
	{
		 get { } //Length: 8
	}

	public ConstraintRole Role
	{
		 get { } //Length: 8
	}

	public Asttree Selector
	{
		 get { } //Length: 8
	}

	private static CompiledIdentityConstraint() { }

	private CompiledIdentityConstraint() { }

	public CompiledIdentityConstraint(XmlSchemaIdentityConstraint constraint, XmlNamespaceManager nsmgr) { }

	public Asttree[] get_Fields() { }

	public ConstraintRole get_Role() { }

	public Asttree get_Selector() { }

}

