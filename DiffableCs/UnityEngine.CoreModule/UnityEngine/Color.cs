namespace UnityEngine;

public struct Color : T, JobParallelForBatchProducer<QuerySortedMeshInstancesJob>
{
	public float r; //Field offset: 0x0
	public float g; //Field offset: 0x4
	public float b; //Field offset: 0x8
	public float a; //Field offset: 0xC

	public static Color black
	{
		 get { } //Length: 20
	}

	public static Color blue
	{
		 get { } //Length: 20
	}

	public static Color clear
	{
		 get { } //Length: 20
	}

	public static Color cyan
	{
		 get { } //Length: 20
	}

	public Color gamma
	{
		 get { } //Length: 176
	}

	public static Color gray
	{
		 get { } //Length: 20
	}

	public static Color gray5
	{
		 get { } //Length: 20
	}

	public static Color green
	{
		 get { } //Length: 20
	}

	public static Color grey
	{
		 get { } //Length: 20
	}

	public float Item
	{
		 get { } //Length: 208
	}

	public Color linear
	{
		 get { } //Length: 176
	}

	public static Color magenta
	{
		 get { } //Length: 20
	}

	public float maxColorComponent
	{
		 get { } //Length: 28
	}

	public static Color red
	{
		 get { } //Length: 20
	}

	public static Color white
	{
		 get { } //Length: 20
	}

	public static Color yellow
	{
		 get { } //Length: 28
	}

	public Color(float r, float g, float b, float a) { }

	public Color(float r, float g, float b) { }

	public override bool Equals(object other) { }

	public bool Equals(Color other) { }

	public bool Equals(in Color other) { }

	public static Color get_black() { }

	public static Color get_blue() { }

	public static Color get_clear() { }

	public static Color get_cyan() { }

	public Color get_gamma() { }

	public static Color get_gray() { }

	public static Color get_gray5() { }

	public static Color get_green() { }

	public static Color get_grey() { }

	public float get_Item(int index) { }

	public Color get_linear() { }

	public static Color get_magenta() { }

	public float get_maxColorComponent() { }

	public static Color get_red() { }

	public static Color get_white() { }

	public static Color get_yellow() { }

	public override int GetHashCode() { }

	public static Color Lerp(Color a, Color b, float t) { }

	public static Color LerpUnclamped(Color a, Color b, float t) { }

	public static Color op_Addition(Color a, Color b) { }

	public static Color op_Division(Color a, float b) { }

	public static bool op_Equality(Color lhs, Color rhs) { }

	public static Vector4 op_Implicit(Color c) { }

	public static Color op_Implicit(Vector4 v) { }

	public static bool op_Inequality(Color lhs, Color rhs) { }

	public static Color op_Multiply(Color a, float b) { }

	public static Color op_Multiply(Color a, Color b) { }

	public static Color op_Subtraction(Color a, Color b) { }

	internal Color RGBMultiplied(float multiplier) { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	public string ToString(string format) { }

	public override string ToString() { }

}

