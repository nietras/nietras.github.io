using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<UnionBenchmarks>();

[MemoryDiagnoser]
public class UnionBenchmarks
{
    ClassIntOrBool _classUnion = new(1);
    StructIntOrBool _structUnion = new(1);

    [Benchmark(Baseline = true)]
    public void ClassUnion()
    {
        _classUnion = _classUnion switch
        {
            int i => ++i > 7 ? new(true) : new(i),
            bool b => b ? new(1) : new(true),
        };
    }

    [Benchmark]
    public void StructUnion()
    {
        _structUnion = _structUnion switch
        {
            int i => ++i > 7 ? new(true) : new(i),
            bool b => b ? new(1) : new(true),
        };
    }
}

union ClassIntOrBool(int, bool);

[Union]
public struct StructIntOrBool : IUnion
{
    private readonly int _intValue;
    private readonly bool _boolValue;
    private enum Tag : byte { None = 0, Int = 1, Bool = 2 }
    private readonly Tag _tag;

    public StructIntOrBool(int value)
    {
        _intValue = value;
        _tag = Tag.Int;
    }

    public StructIntOrBool(bool value)
    {
        _boolValue = value;
        _tag = Tag.Bool;
    }

    public object? Value => _tag switch
    {
        Tag.Int => _intValue,
        Tag.Bool => _boolValue,
        _ => null
    };

    public bool HasValue => _tag != Tag.None;

    public bool TryGetValue(out int value)
    {
        value = _intValue;
        return _tag == Tag.Int;
    }

    public bool TryGetValue(out bool value)
    {
        value = _boolValue;
        return _tag == Tag.Bool;
    }
}
