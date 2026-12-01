//Type is in global namespace

public sealed class HeldKey
{
	private readonly uint[] held; //Field offset: 0x10
	private readonly uint[] mask; //Field offset: 0x18

	public HeldKey(uint[] key) { }

	private HeldKey(HeldKey from) { }

	public HeldKey Copy() { }

	private static void Fill(uint[] words) { }

	public void Into(uint* k) { }

	private static void RandomBytes(byte[] bytes) { }

	public void Remask() { }

	private static uint Rotl(uint v, int c) { }

	private static uint Rotr(uint v, int c) { }

	private static int Turn(int i) { }

	public void Wipe() { }

}

