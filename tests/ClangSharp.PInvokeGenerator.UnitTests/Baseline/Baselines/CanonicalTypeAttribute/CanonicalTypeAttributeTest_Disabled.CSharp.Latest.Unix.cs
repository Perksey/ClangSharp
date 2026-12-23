using System.Runtime.InteropServices;

namespace ClangSharp.Test
{
    public unsafe partial struct MyStruct
    {
        [NativeTypeName("MyFlags")]
        public uint flags;

        [NativeTypeName("MyIntPtr")]
        public int* pointer;

        public int value;

        public uint _bitfield;

        [NativeTypeName("MyUInt : 4")]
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
    public enum MyEnum : uint
    {
        MyEnum_Value0,
    }

    public static unsafe partial class Methods
    {
        [DllImport("ClangSharpPInvokeGenerator", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("MyFlags")]
        public static extern uint MyFunction([NativeTypeName("MyStructAlias *")] MyStruct* s, [NativeTypeName("MyUInt")] uint count, int plain);
    }
}
