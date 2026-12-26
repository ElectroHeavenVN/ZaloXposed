package io.github.electroheavenvn.zaloxposed.utilities.toast;

import android.os.Binder;
import android.os.Parcel;
import android.os.RemoteException;

import io.github.electroheavenvn.zaloxposed.utilities.Logger;

public final class TnBinder extends Binder implements Runnable
{
    public TnBinder()
    {
        attachInterface(null, "android.app.ITransientNotification");
    }

    @Override
    protected boolean onTransact(int code, Parcel data, Parcel reply, int flags) throws RemoteException
    {
        boolean result = false;
        try
        {
            result = nativeOnTransact(code, data, reply, flags);
        }
        catch (Exception e) { Logger.e(e); }
        if (!result)
            result = super.onTransact(code, data, reply, flags);
        return result;
    }

    @Override
    public void run()
    {
        try
        {
            nativeRun();
        }
        catch (Exception e) { Logger.e(e); }
    }

    private native boolean nativeOnTransact(int code, Parcel data, Parcel reply, int flags);

    private native void nativeRun();
}