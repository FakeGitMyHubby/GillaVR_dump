namespace Unity.Mathematics;

public struct int4 : T, PlayFabRequestEvent<LoginWithPSNRequest>
{
	internal sealed class DebuggerProxy
	{

	}

	public int x; //Field offset: 0x0
	public int y; //Field offset: 0x4
	public int z; //Field offset: 0x8
	public int w; //Field offset: 0xC

	public int Item
	{
		 get { } //Length: 8
	}

	public int2 xy
	{
		 get { } //Length: 8
	}

	public int2 zw
	{
		 get { } //Length: 8
	}

	public int4(int x, int y, int z, int w) { }

	public int4(float4 v) { }

	public bool Equals(int4 rhs) { }

	public override bool Equals(object o) { }

	public int get_Item(int index) { }

	public int2 get_xy() { }

	public int2 get_zw() { }

	public override int GetHashCode() { }

	public static int4 op_Explicit(float4 v) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

