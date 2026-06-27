using System;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Arm;
using System.Diagnostics;

namespace Lab11.ArmSimd
{
    public static class VectorOps
    {
        public static float[] Add(float[] a, float[] b)
        {
            var result = new float[a.Length];
            if (Sse.IsSupported) AddSse(a, b, result);
            else if (AdvSimd.IsSupported) AddNeon(a, b, result);
            else
            {
                for (int i = 0; i < a.Length; i++) result[i] = a[i] + b[i];
            }
            return result;
        }

        private static unsafe void AddSse(float[] a, float[] b, float[] result)
        {
            fixed (float* pa = a, pb = b, pr = result)
            {
                for (int i = 0; i <= a.Length - 4; i += 4)
                    Sse.Store(pr + i, Sse.Add(Sse.LoadVector128(pa + i), Sse.LoadVector128(pb + i)));
            }
        }

        private static unsafe void AddNeon(float[] a, float[] b, float[] result)
        {
            fixed (float* pa = a, pb = b, pr = result)
            {
                for (int i = 0; i <= a.Length - 4; i += 4)
                    AdvSimd.Store(pr + i, AdvSimd.Add(AdvSimd.LoadVector128(pa + i), AdvSimd.LoadVector128(pb + i)));
            }
        }
    }

    public static class PrismDetector
    {
        public static bool IsEmulated() => 
            RuntimeInformation.ProcessArchitecture == Architecture.X64 && 
            RuntimeInformation.OSArchitecture == Architecture.Arm64;

        public static void PrintInfo()
        {
            Console.WriteLine($"Proces: {RuntimeInformation.ProcessArchitecture}");
            Console.WriteLine($"OS: {RuntimeInformation.OSArchitecture}");
            Console.WriteLine($"Prism: {IsEmulated()}");
            Console.WriteLine($"SSE: {Sse.IsSupported}");
            Console.WriteLine($"NEON: {AdvSimd.IsSupported}");
        }
    }

    public static class Benchmark
    {
        public static void Run(int size = 1_000_000, int iterations = 100)
        {
            var a = new float[size];
            var b = new float[size];
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++) VectorOps.Add(a, b);
            sw.Stop();
            Console.WriteLine($"Sredni czas: {sw.ElapsedMilliseconds / (double)iterations:F2} ms/iter");
        }
    }
}
