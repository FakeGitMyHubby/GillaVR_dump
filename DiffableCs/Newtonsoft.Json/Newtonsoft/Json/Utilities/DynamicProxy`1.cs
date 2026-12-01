namespace Newtonsoft.Json.Utilities;

internal class DynamicProxy`1
{

	public DynamicProxy`1() { }

	public virtual IEnumerable<string> GetDynamicMemberNames(TKey instance) { }

	public virtual bool TryBinaryOperation(TKey instance, BinaryOperationBinder binder, object arg, out object result) { }

	public virtual bool TryConvert(TKey instance, ConvertBinder binder, out object result) { }

	public virtual bool TryCreateInstance(TKey instance, CreateInstanceBinder binder, object[] args, out object result) { }

	public virtual bool TryDeleteIndex(TKey instance, DeleteIndexBinder binder, object[] indexes) { }

	public virtual bool TryDeleteMember(TKey instance, DeleteMemberBinder binder) { }

	public virtual bool TryGetIndex(TKey instance, GetIndexBinder binder, object[] indexes, out object result) { }

	public virtual bool TryGetMember(TKey instance, GetMemberBinder binder, out object result) { }

	public virtual bool TryInvoke(TKey instance, InvokeBinder binder, object[] args, out object result) { }

	public virtual bool TryInvokeMember(TKey instance, InvokeMemberBinder binder, object[] args, out object result) { }

	public virtual bool TrySetIndex(TKey instance, SetIndexBinder binder, object[] indexes, object value) { }

	public virtual bool TrySetMember(TKey instance, SetMemberBinder binder, object value) { }

	public virtual bool TryUnaryOperation(TKey instance, UnaryOperationBinder binder, out object result) { }

}

