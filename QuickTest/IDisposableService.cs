namespace QuickTest
{
	public interface IDisposableService
	{
		void Dispose();
		Task<bool> IsThisDisposed();
	}
}