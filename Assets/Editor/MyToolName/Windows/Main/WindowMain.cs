using UnityEditor;
using UnityEngine;

namespace MyCompany.Tools.MyToolName
{
    /// <summary>
    /// Main Window (type = WindowType.Main)
    /// </summary>
    public class WindowMain : EditorWindow
    {
        // Constants
        const float SOME_WINDOW_CONSTANT = 0.7f;

        // Class Variables
        WindowMain _window;
        WindowMainState _state;
        WindowMainView _view;
        WindowMainInput _input;

        // Events
        // Usually we don't create events for the window itself, but in any
        // case if needed, you can add here.
        // Most of the cases we listen for view events 

        public static EditorWindow ShowWindow()
        {
            WindowMain window = GetWindow<WindowMain>();

            // Window
            window.titleContent = new GUIContent(
                "Main Window",
                EditorGUIUtility.IconContent("d_Search Icon").image
            );
            window.minSize = new Vector2(800, 500);
            window.maxSize = new Vector2(1600, 700);
            window.position = MyToolNameUtils.GetWindowCenterPosition(window);
            window._window = window;

            // Setup
            window.Setup(window);

            // Show
            window.ShowUtility();
            MyToolName.AddVisibleWindow(WindowType.Main, window);
            MyToolName.Focus(WindowType.Main);

            return window;

        } // ShowWindow

        void Setup(WindowMain window)
        {
            // State
            _state = new WindowMainState()
            {
                SomeValue = 1
            };

            // View and Input
            _view   = new WindowMainView(window);
            _input  = new WindowMainInput();

            // Events
            _view.OnButtonClick += OnButtonClick;

        } // Setup

        void OnGUI()
        {
            WindowMainAction action = _input.Handle(Event.current); // Convert input to possible actions in this window
            HandleUserAction(action);                               // Handle requested actions
            _view.Draw(ref _state);

        } // OnGUI

        void HandleUserAction(WindowMainAction action)
        {
            switch (action)
            {
                case WindowMainAction.OpenWindow2:
                    WindowOptions.ShowWindow();
                    break;

                case WindowMainAction.Close:
                    Close();
                    break;

                case WindowMainAction.CloseAll:
                    MyToolName.CloseAll();
                    break;
            }

        } // HandleUserAction

        void OnButtonClick()
        {
            Debug.Log($">>>> OnButtonClick");
            WindowOptions.ShowWindow();

        } // OnButtonClick

        void OnDestroy()
        {
            MyToolName.Close(WindowType.Main);
            // Unsubscribe Events
            _view.OnButtonClick -= OnButtonClick;

        } // OnDestroy

    } // End of class

} // End of namespace
