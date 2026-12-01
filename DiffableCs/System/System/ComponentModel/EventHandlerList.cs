namespace System.ComponentModel;

public sealed class EventHandlerList : IEqualityComparer<NetConnectionId>
{
	public class X509CertificateEnumerator : T
	{
		private IEnumerator enumerator; //Field offset: 0x10

		public X509Certificate Current
		{
			 get { } //Length: 240
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		public X509CertificateEnumerator(X509CertificateCollection mappings) { }

		public X509Certificate get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private bool System.Collections.IEnumerator.MoveNext() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private ListEntry _head; //Field offset: 0x10
	private Component _parent; //Field offset: 0x18

	public Delegate Item
	{
		 get { } //Length: 96
		 set { } //Length: 164
	}

	internal EventHandlerList(Component parent) { }

	public EventHandlerList() { }

	public void AddHandler(object key, Delegate value) { }

	public void AddHandlers(EventHandlerList listToAddFrom) { }

	public void Dispose() { }

	private ListEntry Find(object key) { }

	public Delegate get_Item(object key) { }

	public void RemoveHandler(object key, Delegate value) { }

	public void set_Item(object key, Delegate value) { }

}

