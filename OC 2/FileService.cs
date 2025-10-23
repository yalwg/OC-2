using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace OC_2
{
    public class FileService
    {
        private const int MAX_PATH = 260;
        private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct WIN32_FIND_DATA
        {
            public FileAttributes dwFileAttributes;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftCreationTime;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftLastAccessTime;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftLastWriteTime;
            public int nFileSizeHigh;
            public int nFileSizeLow;
            public int dwReserved0;
            public int dwReserved1;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_PATH)]
            public string cFileName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)]
            public string cAlternateFileName;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr FindFirstFile(string lpFileName, out WIN32_FIND_DATA lpFindFileData);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool FindNextFile(IntPtr hFindFile, out WIN32_FIND_DATA lpFindFileData);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FindClose(IntPtr hFindFile);

        public int CountHiddenFiles(string path)
        {
            int count = 0;

            try
            {
                var findData = new WIN32_FIND_DATA();
                IntPtr findHandle = FindFirstFile(Path.Combine(path, "*"), out findData);

                if (findHandle == INVALID_HANDLE_VALUE)
                    return 0;

                try
                {
                    do
                    {
                        if (findData.cFileName == "." || findData.cFileName == "..")
                            continue;

                        if ((findData.dwFileAttributes & FileAttributes.Directory) == 0)
                        {
                            if ((findData.dwFileAttributes & FileAttributes.Hidden) != 0)
                                count++;
                        }
                        else
                        {
                            string subDir = Path.Combine(path, findData.cFileName);
                            count += CountHiddenFiles(subDir);
                        }
                    }
                    while (FindNextFile(findHandle, out findData));
                }
                finally
                {
                    FindClose(findHandle);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Игнорируем каталоги без доступа
            }

            return count;
        }
    }
}