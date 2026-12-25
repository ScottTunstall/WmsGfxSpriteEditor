using System.Reflection;

namespace WmsGfxSpriteEditor.Tests.TestHelpers
{
    /// <summary>
    /// Raises the events of a control as if the user had used the mouse on it.
    /// </summary>
    internal static class ControlEvents
    {
        public static void RaiseClick(this Control control)
        {
            Raise(control, "OnClick", EventArgs.Empty);
        }

        public static void RaiseMouseClick(this Control control, MouseButtons button, Point location)
        {
            Raise(control, "OnMouseClick", CreateMouseEventArgs(button, location));
        }

        public static void RaiseMouseDown(this Control control, MouseButtons button, Point location)
        {
            Raise(control, "OnMouseDown", CreateMouseEventArgs(button, location));
        }

        public static void RaiseMouseMove(this Control control, MouseButtons button, Point location)
        {
            Raise(control, "OnMouseMove", CreateMouseEventArgs(button, location));
        }

        public static void RaiseMouseUp(this Control control, MouseButtons button, Point location)
        {
            Raise(control, "OnMouseUp", CreateMouseEventArgs(button, location));
        }

        public static void RaiseMouseWheel(this Control control, int delta)
        {
            Raise(control, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, 0, 0, delta));
        }

        private static MouseEventArgs CreateMouseEventArgs(MouseButtons button, Point location)
        {
            return new MouseEventArgs(button, 1, location.X, location.Y, 0);
        }

        private static void Raise(Control control, string methodName, EventArgs e)
        {
            MethodInfo method = typeof(Control).GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic)!;
            method.Invoke(control, BindingFlags.DoNotWrapExceptions, null, [e], null);
        }
    }
}
