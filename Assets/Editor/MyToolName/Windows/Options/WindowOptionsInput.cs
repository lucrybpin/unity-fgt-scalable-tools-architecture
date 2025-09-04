using UnityEngine;

namespace MyCompany.Tools.MyToolName
{
    /// <summary>
    /// Possible User Actions for Options Window
    /// from MyToolName
    /// </summary>
    public enum WindowOptionsAction
    {
        None,
        Back

    } // Window Options Action

    /// <summary>
    /// Input handler for Options Window
    /// it translates the keyboard input into
    /// possible actions in the window
    /// </summary>
    public class WindowOptionsInput
    {
        public WindowOptionsAction Handle(Event e)
        {
            WindowOptionsAction action = WindowOptionsAction.None;

            if (e.type != EventType.KeyDown)
                return action;

            bool handled = false;

            switch (e.keyCode)
            {
                case KeyCode.Escape:
                    action = WindowOptionsAction.Back;
                    handled = true;
                    break;
            }

            if (handled)
            {
                e.Use();
            }

            return action;

        } // Handle

    } // End of class

} // End of namespace
