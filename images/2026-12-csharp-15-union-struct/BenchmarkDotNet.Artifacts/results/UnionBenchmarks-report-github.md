```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 49.45 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  Job-BNOXRR : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4

IterationTime=300ms  

```
| Method               | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------- |---------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| ClassUnion           | 3.242 ns | 0.0640 ns | 0.1154 ns |  1.00 |    0.00 | 0.0005 |      24 B |        1.00 |
| StructUnion          | 6.928 ns | 0.0038 ns | 0.0032 ns |  2.14 |    0.07 |      - |         - |        0.00 |
| DirectTagUnion       | 2.603 ns | 0.0060 ns | 0.0056 ns |  0.80 |    0.03 |      - |         - |        0.00 |
| UnsafeUnion          | 3.080 ns | 0.0065 ns | 0.0060 ns |  0.95 |    0.03 |      - |         - |        0.00 |
| UnsafeDirectTagUnion | 2.776 ns | 0.0066 ns | 0.0058 ns |  0.86 |    0.03 |      - |         - |        0.00 |
