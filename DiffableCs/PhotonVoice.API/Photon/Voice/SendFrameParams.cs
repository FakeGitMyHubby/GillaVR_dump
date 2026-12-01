namespace Photon.Voice;

public struct SendFrameParams
{
	private readonly bool <TargetMe>k__BackingField; //Field offset: 0x0
	private readonly int[] <TargetPlayers>k__BackingField; //Field offset: 0x8
	private readonly byte <InterestGroup>k__BackingField; //Field offset: 0x10
	private readonly bool <Reliable>k__BackingField; //Field offset: 0x11
	private readonly bool <Encrypt>k__BackingField; //Field offset: 0x12

	public bool Encrypt
	{
		 get { } //Length: 8
	}

	public byte InterestGroup
	{
		 get { } //Length: 8
	}

	public bool Reliable
	{
		 get { } //Length: 8
	}

	public bool TargetMe
	{
		 get { } //Length: 8
	}

	public int[] TargetPlayers
	{
		 get { } //Length: 8
	}

	public SendFrameParams(bool targetMe, int[] targetPlayers, byte interestGroup, bool reliable, bool encrypt) { }

	public bool get_Encrypt() { }

	public byte get_InterestGroup() { }

	public bool get_Reliable() { }

	public bool get_TargetMe() { }

	public int[] get_TargetPlayers() { }

}

