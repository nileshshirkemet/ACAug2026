package app;

import java.io.File;
import java.lang.foreign.FunctionDescriptor;
import java.lang.foreign.Linker;
import java.lang.foreign.SymbolLookup;
import java.lang.foreign.ValueLayout;
import java.lang.invoke.MethodHandle;

public class Program {
    
    public static void main(String[] args) throws Throwable {
        long m = Long.parseLong(args[0]);
        long n = Long.parseLong(args[1]);
        System.load(new File("dijkstra.so").getAbsolutePath());
        MethodHandle gcdHandle = Linker.nativeLinker().downcallHandle(
            SymbolLookup.loaderLookup().findOrThrow("gcd"), 
            FunctionDescriptor.of(ValueLayout.JAVA_LONG, ValueLayout.JAVA_LONG, ValueLayout.JAVA_LONG)
        );
        System.out.printf("G.C.D = %d%n", gcdHandle.invoke(m, n));
    }
}
