namespace System;

public struct Nullable`1
{
	private readonly bool hasValue; //Field offset: 0x0
	internal T value; //Field offset: 0x0

	public bool HasValue
	{
		 get { } //Length: 8
	}

	public T Value
	{
		 get { } //Length: 36
	}

	public Nullable`1(T value) { }

	private static object Box(Nullable<T> o) { }

	public override bool Equals(object other) { }

	public bool get_HasValue() { }

	public T get_Value() { }

	public override int GetHashCode() { }

	public T GetValueOrDefault() { }

	public T GetValueOrDefault(T defaultValue) { }

	public override string ToString() { }

	private static Nullable<T> Unbox(object o) { }

	private static Nullable<T> UnboxExact(object o) { }

}

