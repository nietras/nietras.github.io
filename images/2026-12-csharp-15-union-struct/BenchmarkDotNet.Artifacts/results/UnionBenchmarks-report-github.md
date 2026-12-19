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
| ClassUnion     | 3.159 ns | 0.0514 ns | 0.0456 ns |  1.00 |    0.00 | 0.0005 |      24 B |        1.00 |
| StructUnion    | 6.931 ns | 0.0128 ns | 0.0119 ns |  2.19 |    0.03 |      - |         - |        0.00 |
| DirectTagUnion | 8.250 ns | 0.1478 ns | 0.1383 ns |  2.61 |    0.06 |      - |         - |        0.00 |
