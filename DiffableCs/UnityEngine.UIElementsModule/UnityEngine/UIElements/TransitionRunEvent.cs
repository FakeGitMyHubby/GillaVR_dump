namespace UnityEngine.UIElements;

public sealed class TransitionRunEvent
{
	public struct Enumerator : IEnumerator<T>, T, IEnumerator<T>
	{
		private Enumerator<StylePropertyName> m_Enumerator; //Field offset: 0x0

		public StylePropertyName Current
		{
			 get { } //Length: 60
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 124
		}

		internal Enumerator(Enumerator<StylePropertyName> enumerator) { }

		public void Dispose() { }

		public StylePropertyName get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}


	private static TransitionRunEvent() { }

	public TransitionRunEvent() { }

}

