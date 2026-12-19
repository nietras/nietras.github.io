using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<UnionBenchmarks>();

[MemoryDiagnoser]
public class UnionBenchmarks
{
    ClassIntOrUintOrFloat _classUnion = new(1);
    StructIntOrUintOrFloat _structUnion = new(1);
    StructIntOrUintOrFloat _directTagUnion = new(1);

    [Benchmark(Baseline = true)]
    public void ClassUnion()
    {
        _classUnion = _classUnion switch
        {
            int value => new((uint)(value + 1)),
            uint value => new((float)(value + 1)),
            float value => new((int)(value + 1)),
        };
    }

    [Benchmark]
    public void StructUnion()
    {
        _structUnion = _structUnion switch
        {
            int value => new((uint)(value + 1)),
            uint value => new((float)(value + 1)),
            float value => new((int)(value + 1)),
        };
    }

    [Benchmark]
    public void DirectTagUnion()
    {
        _directTagUnion = _directTagUnion.Increment();
    }
}

public union ClassIntOrUintOrFloat(int, uint, float);

[Union]
[StructLayout(LayoutKind.Explicit)]
public struct StructIntOrUintOrFloat : IUnion
{
    [FieldOffset(0)] readonly int _intValue;
    [FieldOffset(0)] readonly uint _uintValue;
    [FieldOffset(0)] readonly float _floatValue;
    enum Tag : byte { None = 0, Int = 1, Uint = 2, Float = 3 }
    [FieldOffset(4)] readonly Tag _tag;

    public StructIntOrUintOrFloat(int value)
    {
        _intValue = value;
        _tag = Tag.Int;
    }
    public StructIntOrUintOrFloat(uint value)
    {
        _uintValue = value;
        _tag = Tag.Uint;
    }
    public StructIntOrUintOrFloat(float value)
    {
        _floatValue = value;
        _tag = Tag.Float;
    }

    public readonly bool HasValue => _tag != Tag.None;

    public readonly bool TryGetValue(out int value)
    { value = _intValue; return _tag == Tag.Int; }
    public readonly bool TryGetValue(out uint value)
    { value = _uintValue; return _tag == Tag.Uint; }
    public readonly bool TryGetValue(out float value)
    { value = _floatValue; return _tag == Tag.Float; }

    public readonly StructIntOrUintOrFloat Increment() => _tag switch
    {
        Tag.Int => new((uint)(_intValue + 1)),
        Tag.Uint => new((float)(_uintValue + 1)),
        Tag.Float => new((int)(_floatValue + 1)),
        _ => throw new InvalidOperationException()
    };

    public readonly object? Value =>
        throw new NotImplementedException("Never use boxing");
    //_tag switch
    //{
    //    Tag.Int => _intValue,
    //    Tag.Uint => _uintValue,
    //    Tag.Float => _floatValue,
    //    _ => null
    //};

}
