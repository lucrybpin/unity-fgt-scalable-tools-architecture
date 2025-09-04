using UnityEngine;

namespace MyCompany.Tools.MyToolName
{
    /// <summary>
    /// Possible User Actions for Main Window
    /// from MyToolName
    /// </summary>
    public enum WindowMainAction
    {
        None,
        OpenWindow2,
        Close,
        CloseAll,
        
    } // Window Main Action

    /// <summary>
    /// Input handler for Main Window
    /// it translates the keyboard input into
    /// possible actions in the window
    /// </summary>
    public class WindowMainInput
    {
        public WindowMainAction Handle(Event e) // if needed, you can also receive the state of the window
        {
            WindowMainAction action = WindowMainAction.None;

            if (e.type != EventType.KeyDown)
                return action;

            bool handled = false;

            switch (e.keyCode)
            {
                case KeyCode.Return:
                    action = WindowMainAction.OpenWindow2;
                    handled = true;
                    break;

                case KeyCode.Escape:
                    action = WindowMainAction.Close;
                    handled = true;
                    break;

                case KeyCode.BackQuote:
                    action = WindowMainAction.CloseAll;
                    handled = true;
                    break;
            }

            if (handled)
            {
                e.Use();
            }

            return action;

        } // Handle

    } // End of Class

} // End of namespace
