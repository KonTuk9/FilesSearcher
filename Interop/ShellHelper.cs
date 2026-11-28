using System.Runtime.InteropServices;

namespace FilesSearcher.Interop
{
    internal static class ShellHelper
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHELLEXECUTEINFO
        {
            public int cbSize;
            public uint fMask;
            public IntPtr hwnd;
            public string? lpVerb;
            public string? lpFile;
            public string? lpParameters;
            public string? lpDirectory;
            public int nShow;
            public IntPtr hInstApp;
            public IntPtr lpIDList;
            public string? lpClass;
            public IntPtr hkeyClass;
            public uint dwHotKey;
            public IntPtr hIcon;
            public IntPtr hProcess;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool ShellExecuteExW(ref SHELLEXECUTEINFO info);

        public static bool OpenFile(string path)
        {
            SHELLEXECUTEINFO info = new SHELLEXECUTEINFO
            {
                cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(),
                hwnd = App.WindowHandle,
                lpFile = path,
                nShow = 1,
                fMask = 0
            };

            info.fMask = 0;

            return ShellExecuteExW(ref info);
        }

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        static extern bool ShellExecuteEx(ref SHELLEXECUTEINFO lpExecInfo);

        private const int SW_SHOW = 5;
        private const uint SEE_MASK_INVOKEIDLIST = 12;
        public static bool OpenFileProperties(string file)
        {
            SHELLEXECUTEINFO info = new SHELLEXECUTEINFO()
            {
                cbSize= Marshal.SizeOf<SHELLEXECUTEINFO>(),
                hwnd = App.WindowHandle,
                lpVerb = "properties",
                lpFile = file,
                nShow = SW_SHOW,
                fMask = SEE_MASK_INVOKEIDLIST
            };
            return ShellExecuteExW(ref info);
        }
    }
}
