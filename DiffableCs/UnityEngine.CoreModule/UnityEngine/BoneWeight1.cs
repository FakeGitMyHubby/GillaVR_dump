namespace UnityEngine;

public struct BoneWeight1 : T
{
	private float m_Weight; //Field offset: 0x0
	private int m_BoneIndex; //Field offset: 0x4

	public int boneIndex
	{
		 get { } //Length: 8
	}

	public float weight
	{
		 get { } //Length: 8
	}

	public override bool Equals(object other) { }

	public bool Equals(BoneWeight1 other) { }

	public int get_boneIndex() { }

	public float get_weight() { }

	public override int GetHashCode() { }

}

