using System.Runtime.InteropServices;

namespace DemoApp;

class Program
{
    delegate double DepreciationInvoker(int life, int after);

    static void Main(string[] args)
    {
        double p = double.Parse(args[0]);
        int l = int.Parse(args[1]);
        nint lib = NativeLibrary.Load(args[2]);
        nint fnptr = NativeLibrary.GetExport(lib, "depreciation");
        var depr = Marshal.GetDelegateForFunctionPointer<DepreciationInvoker>(fnptr);
        for(int n = 1; n < l; ++n)
        {
            double d = depr(l, n);
            Console.WriteLine("{0, -6}{1, 12:0.00}", n, p * (1 - d));
        }
        NativeLibrary.Free(lib);
        
    }
}
