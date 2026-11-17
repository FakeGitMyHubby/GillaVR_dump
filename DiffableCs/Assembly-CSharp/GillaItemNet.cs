//Type is in global namespace

[NetworkBehaviourWeaved(16)]
public class GillaItemNet : NetworkBehaviour, TKey, T
{
	private const float GoneFor = null; //Field offset: 0x0
	public GillaItem item; //Field offset: 0x68
	[DefaultForProperty("Holder", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _Holder; //Field offset: 0x70
	[DefaultForProperty("LastHolder", 1, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _LastHolder; //Field offset: 0x74
	[DefaultForProperty("Gone", 2, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Gone; //Field offset: 0x78
	[DefaultForProperty("GoneAt", 3, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _GoneAt; //Field offset: 0x7C
	[DefaultForProperty("Stirred", 4, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _Stirred; //Field offset: 0x80
	[DefaultForProperty("Eats", 5, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _Eats; //Field offset: 0x84
	[DefaultForProperty("EatenBy", 6, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _EatenBy; //Field offset: 0x88
	[DefaultForProperty("PaidTo", 7, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _PaidTo; //Field offset: 0x89
	[DefaultForProperty("InHand", 8, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _InHand; //Field offset: 0x8D
	[DefaultForProperty("InHandAt", 9, 3)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector3 _InHandAt; //Field offset: 0x90
	[DefaultForProperty("InHandTurn", 12, 4)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Quaternion _InHandTurn; //Field offset: 0x9C
	private int seenEats; //Field offset: 0xAC
	private float nextClaim; //Field offset: 0xB0
	private float knockCool; //Field offset: 0xB4
	private Vector3 lastAt; //Field offset: 0xB8
	private Vector3 lastVelocity; //Field offset: 0xC4

	[Networked]
	[NetworkedWeaved(6, 1)]
	private byte EatenBy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(5, 1)]
	private int Eats
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(2, 1)]
	private NetworkBool Gone
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(3, 1)]
	private float GoneAt
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool HeldByOther
	{
		 get { } //Length: 200
	}

	public bool HeldLastByMe
	{
		 get { } //Length: 188
	}

	[Networked]
	[NetworkedWeaved(0, 1)]
	private PlayerRef Holder
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(8, 1)]
	private byte InHand
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(9, 3)]
	private Vector3 InHandAt
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(12, 4)]
	private Quaternion InHandTurn
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(1, 1)]
	private PlayerRef LastHolder
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	[Networked]
	[NetworkedWeaved(7, 1)]
	private PlayerRef PaidTo
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool PaysMe
	{
		 get { } //Length: 188
	}

	[Networked]
	[NetworkedWeaved(4, 1)]
	private float Stirred
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public GillaItemNet() { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	public override void FixedUpdateNetwork() { }

	private byte get_EatenBy() { }

	private int get_Eats() { }

	private NetworkBool get_Gone() { }

	private float get_GoneAt() { }

	public bool get_HeldByOther() { }

	public bool get_HeldLastByMe() { }

	private PlayerRef get_Holder() { }

	private byte get_InHand() { }

	private Vector3 get_InHandAt() { }

	private Quaternion get_InHandTurn() { }

	private PlayerRef get_LastHolder() { }

	public bool get_Live() { }

	private PlayerRef get_PaidTo() { }

	public bool get_PaysMe() { }

	private float get_Stirred() { }

	private void Glue() { }

	private void Knock() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void RemoveFromRoom() { }

	public override void Render() { }

	private void set_EatenBy(byte value) { }

	private void set_Eats(int value) { }

	private void set_Gone(NetworkBool value) { }

	private void set_GoneAt(float value) { }

	private void set_Holder(PlayerRef value) { }

	private void set_InHand(byte value) { }

	private void set_InHandAt(Vector3 value) { }

	private void set_InHandTurn(Quaternion value) { }

	private void set_LastHolder(PlayerRef value) { }

	private void set_PaidTo(PlayerRef value) { }

	private void set_Stirred(float value) { }

	public override void Spawned() { }

	public void StateAuthorityChanged() { }

	public void Swallowed(int recycler) { }

	public void TakeOver() { }

	private void Update() { }

}

