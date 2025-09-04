using System.Collections.Generic;
using UnityEditor;

namespace MyCompany.Tools.MyToolName
{
    /// <summary>
    /// Entry point of the tool you are building.
    /// It holds the topp level control of the tool
    /// </summary>
    public class MyToolName
    {
        public static MyToolNameState State;

        // Ctor
        static MyToolName()
        {
            // Here you write the initial state values of your tool
            State = new MyToolNameState()
            {
                VisibleWindows = new Dictionary<WindowType, EditorWindow>()
            };
        }

        // How the user can open your tool? Here we describre it
        [MenuItem("Tools/My Tool Name #g")] // # = shift/command (mac), % = control, & = alt/option(mac)
        public static void ShowWindow()
        {
            EditorWindow mainWindow = WindowMain.ShowWindow();
        }

        public static bool AddVisibleWindow(WindowType windowType, EditorWindow newWindow)
        {
            if (!MyToolName.State.VisibleWindows.ContainsKey(windowType))
            {
                MyToolName.State.VisibleWindows[windowType] = newWindow;
                return true;
            }
            return false;

        } // AddVisibleWindow

        public static bool Close(WindowType windowType)
        {
            if (MyToolName.State.VisibleWindows.TryGetValue(windowType, out EditorWindow window))
            {
                MyToolName.State.VisibleWindows.Remove(windowType);
                return true;
            }
            return false;

        } // Close

        public static void CloseAll()
        {
            List<EditorWindow> windowsToClose = new List<EditorWindow>(MyToolName.State.VisibleWindows.Values);
            foreach (EditorWindow window in windowsToClose)
            {
                EditorWindow editorWindow = (EditorWindow)window;
                editorWindow.Close();
            }

        } // CloseAll

        public static bool Focus(WindowType windowType)
        {
            if (MyToolName.State.VisibleWindows.TryGetValue(windowType, out EditorWindow window))
            {
                window.Focus();
                return true;
            }
            return false;

        } // Focus

    } // End of class

} // End of namespace
