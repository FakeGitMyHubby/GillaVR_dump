namespace Mono.Security.X509;

public class X520
{
	public abstract class AttributeTypeAndValue
	{
		private string oid; //Field offset: 0x10
		private string attrValue; //Field offset: 0x18
		private int upperBound; //Field offset: 0x20
		private byte encoding; //Field offset: 0x24

		public ASN1 ASN1
		{
			 get { } //Length: 8
		}

		public string Value
		{
			 get { } //Length: 8
			 set { } //Length: 176
		}

		protected AttributeTypeAndValue(string oid, int upperBound) { }

		protected AttributeTypeAndValue(string oid, int upperBound, byte encoding) { }

		public ASN1 get_ASN1() { }

		public string get_Value() { }

		internal ASN1 GetASN1(byte encoding) { }

		internal ASN1 GetASN1() { }

		public byte[] GetBytes(byte encoding) { }

		public byte[] GetBytes() { }

		private byte SelectBestEncoding() { }

		public void set_Value(string value) { }

	}

	public class CommonName : AttributeTypeAndValue
	{

		public CommonName() { }

	}

	public class CountryName : AttributeTypeAndValue
	{

		public CountryName() { }

	}

	public class DnQualifier : AttributeTypeAndValue
	{

		public DnQualifier() { }

	}

	public class DomainComponent : AttributeTypeAndValue
	{

		public DomainComponent() { }

	}

	public class EmailAddress : AttributeTypeAndValue
	{

		public EmailAddress() { }

	}

	public class GivenName : AttributeTypeAndValue
	{

		public GivenName() { }

	}

	public class LocalityName : AttributeTypeAndValue
	{

		public LocalityName() { }

	}

	public class Name : AttributeTypeAndValue
	{

		public Name() { }

	}

	public class Names
	{
		public const string Personal = null; //Field offset: 0x0
		public const string OtherPeople = null; //Field offset: 0x0
		public const string IntermediateCA = null; //Field offset: 0x0
		public const string TrustedRoot = null; //Field offset: 0x0
		public const string Untrusted = null; //Field offset: 0x0

		public Names() { }

	}

	public class Oid : AttributeTypeAndValue
	{

		public Oid(string oid) { }

	}

	public class OrganizationalUnitName : AttributeTypeAndValue
	{

		public OrganizationalUnitName() { }

	}

	public class OrganizationName : AttributeTypeAndValue
	{

		public OrganizationName() { }

	}

	public class SerialNumber : AttributeTypeAndValue
	{

		public SerialNumber() { }

	}

	public class StateOrProvinceName : AttributeTypeAndValue
	{

		public StateOrProvinceName() { }

	}

	public class Surname : AttributeTypeAndValue
	{

		public Surname() { }

	}

	public class Title : AttributeTypeAndValue
	{

		public Title() { }

	}

	public class UserId : AttributeTypeAndValue
	{

		public UserId() { }

	}


	public X520() { }

}

