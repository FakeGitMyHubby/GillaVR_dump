namespace System.Runtime.Serialization;

internal sealed class EnumDataContract : DataContract
{
	private class CriticalHelper
	{
		private DataContract memberTypeContract; //Field offset: 0x10
		private string name; //Field offset: 0x18
		private int order; //Field offset: 0x20
		private bool isRequired; //Field offset: 0x24
		private bool emitDefaultValue; //Field offset: 0x25
		private bool isNullable; //Field offset: 0x26
		private bool isGetOnlyCollection; //Field offset: 0x27
		private MemberInfo memberInfo; //Field offset: 0x28
		private bool hasConflictingNameAndType; //Field offset: 0x30
		private DataMember conflictingMember; //Field offset: 0x38

		internal DataMember ConflictingMember
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal bool EmitDefaultValue
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal bool HasConflictingNameAndType
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal bool IsGetOnlyCollection
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal bool IsNullable
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal bool IsRequired
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal MemberInfo MemberInfo
		{
			 get { } //Length: 8
		}

		internal Type MemberType
		{
			 get { } //Length: 256
		}

		internal DataContract MemberTypeContract
		{
			 get { } //Length: 200
		}

		internal string Name
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal int Order
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal CriticalHelper(MemberInfo memberInfo) { }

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

		internal void set_ConflictingMember(DataMember value) { }

		internal void set_EmitDefaultValue(bool value) { }

		internal void set_HasConflictingNameAndType(bool value) { }

		internal void set_IsGetOnlyCollection(bool value) { }

		internal void set_IsNullable(bool value) { }

		internal void set_IsRequired(bool value) { }

		internal void set_Name(string value) { }

		internal void set_Order(int value) { }

	}

	private EnumDataContractCriticalHelper helper; //Field offset: 0x28

	internal override bool CanContainReferences
	{
		 get { } //Length: 8
	}

	private XmlDictionaryString[] ChildElementNames
	{
		 get { } //Length: 24
	}

	internal bool IsFlags
	{
		 get { } //Length: 24
	}

	internal bool IsULong
	{
		 get { } //Length: 24
	}

	internal List<DataMember> Members
	{
		 get { } //Length: 24
	}

	internal List<long> Values
	{
		 get { } //Length: 24
	}

	internal EnumDataContract(Type type) { }

	internal override bool Equals(object other, Dictionary<DataContractPairKey, object> checkedContracts) { }

	internal override bool get_CanContainReferences() { }

	private XmlDictionaryString[] get_ChildElementNames() { }

	internal bool get_IsFlags() { }

	internal bool get_IsULong() { }

	internal List<DataMember> get_Members() { }

	internal List<long> get_Values() { }

	public override int GetHashCode() { }

	internal object ReadEnumValue(XmlReaderDelegator reader) { }

	private long ReadEnumValue(string value, int index, int count) { }

	public override object ReadXmlValue(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context) { }

	internal void WriteEnumValue(XmlWriterDelegator writer, object value) { }

	public override void WriteXmlValue(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context) { }

}

