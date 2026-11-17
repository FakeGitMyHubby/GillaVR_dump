namespace UnityEngine;

public abstract class CustomYieldInstruction : AlignOfHelper<CpuCopyRange<ushort>>
{

	public object Current
	{
		 get { } //Length: 8
	}

	public abstract bool keepWaiting
	{
		 get { } //Length: 0
	}

	protected CustomYieldInstruction() { }

	public object get_Current() { }

	public abstract bool get_keepWaiting() { }

	public bool MoveNext() { }

	public virtual void Reset() { }

}

