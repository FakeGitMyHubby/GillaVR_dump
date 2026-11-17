namespace System.Dynamic;

public class DynamicMetaObject
{
	public static readonly DynamicMetaObject[] EmptyMetaObjects; //Field offset: 0x0
	private static readonly object s_noValueSentinel; //Field offset: 0x8
	private readonly object _value; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BindingRestrictions <Restrictions>k__BackingField; //Field offset: 0x20

	public Expression Expression
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasValue
	{
		 get { } //Length: 104
	}

	public Type LimitType
	{
		 get { } //Length: 52
	}

	public BindingRestrictions Restrictions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type RuntimeType
	{
		 get { } //Length: 116
	}

	public object Value
	{
		 get { } //Length: 36
	}

	private static DynamicMetaObject() { }

	public DynamicMetaObject(Expression expression, BindingRestrictions restrictions) { }

	public DynamicMetaObject(Expression expression, BindingRestrictions restrictions, object value) { }

	public virtual DynamicMetaObject BindBinaryOperation(BinaryOperationBinder binder, DynamicMetaObject arg) { }

	public virtual DynamicMetaObject BindConvert(ConvertBinder binder) { }

	public virtual DynamicMetaObject BindCreateInstance(CreateInstanceBinder binder, DynamicMetaObject[] args) { }

	public virtual DynamicMetaObject BindDeleteIndex(DeleteIndexBinder binder, DynamicMetaObject[] indexes) { }

	public virtual DynamicMetaObject BindDeleteMember(DeleteMemberBinder binder) { }

	public virtual DynamicMetaObject BindGetIndex(GetIndexBinder binder, DynamicMetaObject[] indexes) { }

	public virtual DynamicMetaObject BindGetMember(GetMemberBinder binder) { }

	public virtual DynamicMetaObject BindInvoke(InvokeBinder binder, DynamicMetaObject[] args) { }

	public virtual DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args) { }

	public virtual DynamicMetaObject BindSetIndex(SetIndexBinder binder, DynamicMetaObject[] indexes, DynamicMetaObject value) { }

	public virtual DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value) { }

	public virtual DynamicMetaObject BindUnaryOperation(UnaryOperationBinder binder) { }

	public static DynamicMetaObject Create(object value, Expression expression) { }

	[CompilerGenerated]
	public Expression get_Expression() { }

	public bool get_HasValue() { }

	public Type get_LimitType() { }

	[CompilerGenerated]
	public BindingRestrictions get_Restrictions() { }

	public Type get_RuntimeType() { }

	public object get_Value() { }

	public virtual IEnumerable<string> GetDynamicMemberNames() { }

}

