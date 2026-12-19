```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 9950X3D2 4.29GHz, 1 CPU, 32 logical and 16 physical cores
Memory: 61.61 GB Total, 49.5 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4


```
| Method         | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------- |---------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| ClassUnion     | 3.381 ns | 0.0667 ns | 0.0867 ns |  1.00 |    0.00 | 0.0005 |      24 B |        1.00 |
| StructUnion    | 6.933 ns | 0.0139 ns | 0.0130 ns |  2.05 |    0.05 |      - |         - |        0.00 |
| DirectTagUnion | 2.634 ns | 0.0306 ns | 0.0286 ns |  0.78 |    0.02 |      - |         - |        0.00 |
| UnsafeUnion    | 3.168 ns | 0.0028 ns | 0.0023 ns |  0.94 |    0.02 |      - |         - |        0.00 |
