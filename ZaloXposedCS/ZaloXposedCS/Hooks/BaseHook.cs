namespace EHVN.ZaloXposedCS.Hooks;

internal abstract class BaseHook
{
    /// <summary>
    /// Runs on main thread
    /// </summary>
    public abstract void InstallHooks();

    /// <summary>
    /// Runs on worker thread
    /// </summary>
    public abstract void InstallHooksOnWorkerThread();
}
