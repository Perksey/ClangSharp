using System.Runtime.InteropServices;

namespace ClangSharp.Test
{
    public unsafe partial struct MyStruct
    {
        [NativeTypeName("MyFlags")]
        [CanonicalType("unsigned int")]
        public uint flags;

        [NativeTypeName("MyIntPtr")]
        [CanonicalType("int *")]
        public int* pointer;

        public int value;

        public uint _bitfield;

        [NativeTypeName("MyUInt : 4")]
        [CanonicalType("unsigned int : 4")]
        public uint bits
        {
            readonly get
            {
                return _bitfield & 0xFu;
            }

            set
            {
                _bitfield = (_bitfield & ~0xFu) | (value & 0xFu);
            }
        }
    }

    [NativeTypeName("MyUInt")]
    [CanonicalType("unsigned int")]
    public enum MyEnum : uint
    {
        MyEnum_Value0,
    }

    public static unsafe partial class Methods
    {
        [DllImport("ClangSharpPInvokeGenerator", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("MyFlags")]
        [return: CanonicalType("unsigned int")]
        public static extern uint MyFunction([NativeTypeName("MyStructAlias *")] [CanonicalType("MyStruct *")] MyStruct* s, [NativeTypeName("MyUInt")] [CanonicalType("unsigned int")] uint count, int plain);
    }
}
