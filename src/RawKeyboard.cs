using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class RawKeyboard
{
    internal const int InputMessage = 0x00FF;

    private const uint InputSink = 0x00000100;
    private const uint ReadInput = 0x10000003;
    private const uint KeyboardType = 1;
    private const ushort KeyBreak = 1;
    private static readonly uint HeaderSize = (uint)Marshal.SizeOf(typeof(InputHeader));
    private static readonly uint KeyboardSize = HeaderSize + (uint)Marshal.SizeOf(typeof(KeyboardData));
    private static readonly uint BufferSize = (uint)Marshal.SizeOf(typeof(RawInput));

    public static void Register(IntPtr window)
    {
        // Generic desktop keyboard. InputSink also delivers transitions while Dota has focus.
        var device = new InputDevice { UsagePage = 1, Usage = 6, Flags = InputSink, Target = window };
        if (!RegisterRawInputDevices(ref device, 1, (uint)Marshal.SizeOf(typeof(InputDevice))))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
    }

    public static Modifiers ReadHeldKeys()
    {
        var held = Modifiers.None;
        for (int key = (int)Keys.F5; key <= (int)Keys.F8; key++)
        {
            if (GetAsyncKeyState(key) < 0)
            {
                held |= FromVirtualKey(key);
            }
        }

        return held;
    }

    public static bool TryRead(IntPtr handle, out Modifiers key, out bool pressed)
    {
        uint size = BufferSize;
        RawInput input;
        key = Modifiers.None;
        pressed = false;
        uint copied = GetRawInputData(handle, ReadInput, out input, ref size, HeaderSize);
        if (copied < KeyboardSize || copied > BufferSize
            || input.Header.Type != KeyboardType)
        {
            return false;
        }

        key = FromVirtualKey(input.Data.Keyboard.VirtualKey);
        pressed = (input.Data.Keyboard.Flags & KeyBreak) == 0;
        return key != Modifiers.None;
    }

    private static Modifiers FromVirtualKey(int key)
    {
        return key >= (int)Keys.F5 && key <= (int)Keys.F8
            ? (Modifiers)(1 << (key - (int)Keys.F5)) : Modifiers.None;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct InputDevice
    {
        internal ushort UsagePage;
        internal ushort Usage;
        internal uint Flags;
        internal IntPtr Target;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct InputHeader
    {
        internal uint Type;
        internal uint Size;
        internal IntPtr Device;
        internal IntPtr Parameter;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RawInput
    {
        internal InputHeader Header;
        internal InputData Data;
    }

    // The Windows union also accommodates the 24-byte RAWMOUSE payload.
    [StructLayout(LayoutKind.Explicit, Size = 24)]
    private struct InputData
    {
        [FieldOffset(0)]
        internal KeyboardData Keyboard;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardData
    {
        internal ushort MakeCode;
        internal ushort Flags;
        internal ushort Reserved;
        internal ushort VirtualKey;
        internal uint Message;
        internal uint ExtraInformation;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterRawInputDevices(ref InputDevice device, uint count, uint size);

    [DllImport("user32.dll")]
    private static extern uint GetRawInputData(IntPtr input, uint command, out RawInput data,
        ref uint size, uint headerSize);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int key);
}
