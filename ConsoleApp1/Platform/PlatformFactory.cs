using System;
using System.Runtime.InteropServices;

namespace ConsoleApp1.Platform;

public static class PlatformFactory
{
    public static IPlatformInput CreateInput()
    {
#if PLATFORM_WINDOWS
        return new WindowsPlatformInput();
#elif PLATFORM_MAC
        return new MacPlatformInput();
#elif PLATFORM_LINUX
        return new LinuxPlatformInput();
#else
        throw new PlatformNotSupportedException(
            $"Platform '{RuntimeInformation.OSDescription}' is not supported.");
#endif
    }
}
