namespace System.Reflection;

internal sealed class SignatureConstructedGenericType : SignatureType
{
	private readonly Type _genericTypeDefinition; //Field offset: 0x18
	private readonly Type[] _genericTypeArguments; //Field offset: 0x20

	public sealed override bool ContainsGenericParameters
	{
		 get { } //Length: 116
	}

	internal sealed override SignatureType ElementType
	{
		 get { } //Length: 8
	}

	public sealed override int GenericParameterPosition
	{
		 get { } //Length: 76
	}

	public sealed override Type[] GenericTypeArguments
	{
		 get { } //Length: 120
	}

	public sealed override bool IsConstructedGenericType
	{
		 get { } //Length: 8
	}

	public sealed override bool IsGenericMethodParameter
	{
		 get { } //Length: 8
	}

	public sealed override bool IsGenericParameter
	{
		 get { } //Length: 8
	}

	public sealed override bool IsGenericTypeDefinition
	{
		 get { } //Length: 8
	}

	public sealed override bool IsSZArray
	{
		 get { } //Length: 8
	}

	public sealed override bool IsVariableBoundArray
	{
		 get { } //Length: 8
	}

	public sealed override string Name
	{
		 get { } //Length: 28
	}

	public sealed override string Namespace
	{
		 get { } //Length: 32
	}

	internal SignatureConstructedGenericType(Type genericTypeDefinition, Type[] typeArguments) { }

	public sealed override bool get_ContainsGenericParameters() { }

	internal sealed override SignatureType get_ElementType() { }

	public sealed override int get_GenericParameterPosition() { }

	public sealed override Type[] get_GenericTypeArguments() { }

	public sealed override bool get_IsConstructedGenericType() { }

	public sealed override bool get_IsGenericMethodParameter() { }

	public sealed override bool get_IsGenericParameter() { }

	public sealed override bool get_IsGenericTypeDefinition() { }

	public sealed override bool get_IsSZArray() { }

	public sealed override bool get_IsVariableBoundArray() { }

	public sealed override string get_Name() { }

	public sealed override string get_Namespace() { }

	public sealed override int GetArrayRank() { }

	public sealed override Type[] GetGenericArguments() { }

	public sealed override Type GetGenericTypeDefinition() { }

	protected sealed override bool HasElementTypeImpl() { }

	protected sealed override bool IsArrayImpl() { }

	protected sealed override bool IsByRefImpl() { }

	protected sealed override bool IsPointerImpl() { }

	public sealed override string ToString() { }

}

