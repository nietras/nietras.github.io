using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<UnionBenchmarks>();

[IterationTime(300)]
[MemoryDiagnoser]
public class UnionBenchmarks
{
    ClassIntOrUintOrFloat _classUnion = new(1);
    StructIntOrUintOrFloat _structUnion = new(1);
    UnsafeIntOrUintOrFloat _unsafeUnion = new(1);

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
        _structUnion.Increment();
    }

    [Benchmark]
    public void UnsafeUnion()
    {
        _unsafeUnion = _unsafeUnion switch
        {
            int value => new((uint)(value + 1)),
            uint value => new((float)(value + 1)),
            float value => new((int)(value + 1)),
        };
    }

    [Benchmark]
    public void UnsafeDirectTagUnion()
    {
        _unsafeUnion.Increment();
    }
}

public union ClassIntOrUintOrFloat(int, uint, float);

[Union]
[StructLayout(LayoutKind.Explicit)]
public struct StructIntOrUintOrFloat : IUnion
{
    [FieldOffset(0)] int _intValue;
    [FieldOffset(0)] uint _uintValue;
    [FieldOffset(0)] float _floatValue;
    enum Tag : byte { None = 0, Int = 1, Uint = 2, Float = 3 }
    [FieldOffset(4)] Tag _tag;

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Increment()
    {
        switch (_tag)
        {
            case Tag.Int:
                _uintValue = (uint)(_intValue + 1);
                _tag = Tag.Uint;
                break;
            case Tag.Uint:
                _floatValue = (float)(_uintValue + 1);
                _tag = Tag.Float;
                break;
            case Tag.Float:
                _intValue = (int)(_floatValue + 1);
                _tag = Tag.Int;
                break;
        }
    }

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

[Union]
public struct UnsafeIntOrUintOrFloat : IUnion
{
    uint _value;
    enum Tag : byte { None = 0, Int = 1, Uint = 2, Float = 3 }
    Tag _tag;

    public UnsafeIntOrUintOrFloat(int value)
    {
        _value = Unsafe.As<int, uint>(ref value);
        _tag = Tag.Int;
    }
    public UnsafeIntOrUintOrFloat(uint value)
    {
        _value = value;
        _tag = Tag.Uint;
    }
    public UnsafeIntOrUintOrFloat(float value)
    {
        _value = Unsafe.As<float, uint>(ref value);
        _tag = Tag.Float;
    }

    public readonly bool HasValue => _tag != Tag.None;

    public bool TryGetValue(out int value)
    { value = Unsafe.As<uint, int>(ref _value); return _tag == Tag.Int; }
    public bool TryGetValue(out uint value)
    { value = _value; return _tag == Tag.Uint; }
    public bool TryGetValue(out float value)
    { value = Unsafe.As<uint, float>(ref _value); return _tag == Tag.Float; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Increment()
    {
        switch (_tag)
        {
            case Tag.Int:
                _value = (uint)(Unsafe.As<uint, int>(ref _value) + 1);
                _tag = Tag.Uint;
                break;
            case Tag.Uint:
                float value = (float)(_value + 1);
                _value = Unsafe.As<float, uint>(ref value);
                _tag = Tag.Float;
                break;
            case Tag.Float:
                _value = (uint)(int)(Unsafe.As<uint, float>(ref _value) + 1);
                _tag = Tag.Int;
                break;
        }
    }

    public readonly object? Value =>
        throw new NotImplementedException("Never use boxing");
}
