namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
internal struct Specificity : T, T2
{
	[SerializeField]
	private int m_Score; //Field offset: 0x0

	public byte classScore
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public byte idScore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte typeScore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Specificity(int score) { }

	public int CompareTo(Specificity other) { }

	public bool Equals(Specificity other) { }

	public override bool Equals(object obj) { }

	public byte get_classScore() { }

	public byte get_idScore() { }

	public byte get_typeScore() { }

	public override int GetHashCode() { }

	private static byte GetValueFromMask(int value, int offset) { }

	public static int op_Implicit(Specificity specificity) { }

	public static Specificity op_Implicit(int specificityScore) { }

	public void set_classScore(byte value) { }

	public void set_idScore(byte value) { }

	public void set_typeScore(byte value) { }

	private static void SetValueWithMask(ref int score, byte value, int offset) { }

	public override string ToString() { }

}

