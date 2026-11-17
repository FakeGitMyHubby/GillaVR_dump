namespace System.Reflection;

internal abstract class SignatureHasElementType : SignatureType
{
	private readonly SignatureType _elementType; //Field offset: 0x18

	public sealed override bool ContainsGenericParameters
	{
		 get { } //Length: 32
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
		 get { } //Length: 116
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

	public abstract bool IsSZArray
	{
		 get { } //Length: 0
	}

	public abstract bool IsVariableBoundArray
	{
		 get { } //Length: 0
	}

	public sealed override string Name
	{
		 get { } //Length: 84
	}

	public sealed override string Namespace
	{
		 get { } //Length: 32
	}

	protected abstract string Suffix
	{
		 get { } //Length: 0
	}

	protected SignatureHasElementType(SignatureType elementType) { }

	public sealed override bool get_ContainsGenericParameters() { }

	internal sealed override SignatureType get_ElementType() { }

	public sealed override int get_GenericParameterPosition() { }

	public sealed override Type[] get_GenericTypeArguments() { }

	public sealed override bool get_IsConstructedGenericType() { }

	public sealed override bool get_IsGenericMethodParameter() { }

	public sealed override bool get_IsGenericParameter() { }

	public sealed override bool get_IsGenericTypeDefinition() { }

	public abstract bool get_IsSZArray() { }

	public abstract bool get_IsVariableBoundArray() { }

	public sealed override string get_Name() { }

	public sealed override string get_Namespace() { }

	protected abstract string get_Suffix() { }

	public abstract int GetArrayRank() { }

	public sealed override Type[] GetGenericArguments() { }

	public sealed override Type GetGenericTypeDefinition() { }

	protected sealed override bool HasElementTypeImpl() { }

	protected abstract bool IsArrayImpl() { }

	protected abstract bool IsByRefImpl() { }

	protected abstract bool IsPointerImpl() { }

	public sealed override string ToString() { }

}

