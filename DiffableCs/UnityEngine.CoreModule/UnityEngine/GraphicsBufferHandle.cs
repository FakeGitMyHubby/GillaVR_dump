namespace UnityEngine;

public struct GraphicsBufferHandle : JobParallelForBatchProducer<T>
{
	public readonly uint value; //Field offset: 0x0

	public override bool Equals(object obj) { }

	public bool Equals(GraphicsBufferHandle other) { }

	public override int GetHashCode() { }

}

