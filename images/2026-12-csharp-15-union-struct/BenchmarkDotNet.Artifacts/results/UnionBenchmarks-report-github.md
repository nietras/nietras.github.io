```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 49.41 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  Job-BNOXRR : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4

IterationTime=300ms  

```
| Method               | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------- |---------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| ClassUnion           | 3.375 ns | 0.0654 ns | 0.0753 ns |  1.00 |    0.00 | 0.0005 |      24 B |        1.00 |
| StructUnion          | 6.933 ns | 0.0116 ns | 0.0097 ns |  2.06 |    0.05 |      - |         - |        0.00 |
| DirectTagUnion       | 2.685 ns | 0.0133 ns | 0.0125 ns |  0.80 |    0.02 |      - |         - |        0.00 |
| UnsafeUnion          | 3.105 ns | 0.0178 ns | 0.0166 ns |  0.92 |    0.02 |      - |         - |        0.00 |
| UnsafeDirectTagUnion | 2.830 ns | 0.0038 ns | 0.0031 ns |  0.84 |    0.02 |      - |         - |        0.00 |
