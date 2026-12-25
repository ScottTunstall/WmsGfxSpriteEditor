using System.Runtime.InteropServices;

namespace WmsGfxSpriteEditor.Tests.TestHelpers
{
    /// <summary>
    /// Makes the Ctrl key look pressed or released to the test's thread, whatever the real keyboard is doing.
    /// </summary>
    internal sealed class ControlKey : IDisposable
    {
        private const int KeyCount = 256;
        private const int VirtualKeyControl = 0x11;
        private const byte Pressed = 0x80;

        private readonly byte[] _oldKeyStates = new byte[KeyCount];

        private ControlKey(bool isPressed)
        {
            Assert.True(GetKeyboardState(_oldKeyStates));

            byte[] keyStates = [.. _oldKeyStates];
            keyStates[VirtualKeyControl] = isPressed ? Pressed : (byte)0;
            Assert.True(SetKeyboardState(keyStates));
        }

        public static ControlKey Press()
        {
            return new ControlKey(true);
        }

        public static ControlKey Release()
        {
            return new ControlKey(false);
        }

        public void Dispose()
        {
            _ = SetKeyboardState(_oldKeyStates);
        }

#pragma warning disable SYSLIB1054 // Would need unsafe code to be allowed

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetKeyboardState([Out] byte[] keyStates);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetKeyboardState([In] byte[] keyStates);

#pragma warning restore SYSLIB1054
    }
}
