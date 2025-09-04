using UnityEditor;
using UnityEngine;

namespace MyCompany.Tools.MyToolName
{
    /// <summary>
    /// Options Window (type = WindowType.Options)
    /// </summary>
    public class WindowOptions : EditorWindow
    {
        // Constants
        const int SOME_OPTIONS_CONSTANT = 7;

        // Class Variables
        WindowOptions _window;
        WindowOptionsState _state;
        WindowOptionsView _view;
        WindowOptionsInput _input;

        // Events

        public static EditorWindow ShowWindow()
        {
            WindowOptions window = GetWindow<WindowOptions>();

            // Window
            window.titleContent = new GUIContent(
                "Main Window",
                EditorGUIUtility.IconContent("d_Search Icon").image
            );
            window.minSize = new Vector2(300, 150);
            window.maxSize = new Vector2(300, 160);
            window.position = MyToolNameUtils.GetWindowCenterPosition(window);
            window._window = window;

            // Setup
            window.Setup(window);

            // Show
            window.ShowUtility();
            MyToolName.AddVisibleWindow(WindowType.Options, window);
            MyToolName.Focus(WindowType.Options);

            return window;

        } // ShowWindow

        void Setup(WindowOptions window)
        {
            // State
            _state = new WindowOptionsState()
            {
                WindowTitle = "Options Window",
                IsEnabled = false
            };

            // View and Input
            _view = new WindowOptionsView(window);
            _input = new WindowOptionsInput();

            // Events
            _view.OnApplySettingsButtonClick += ShowRandomNumber;

        } // Setup

        void OnGUI()
        {
            WindowOptionsAction action = _input.Handle(Event.current);
            HandleUserAction(action);
            _view.Draw(ref _state);

        } // OnGUI

        void HandleUserAction(WindowOptionsAction action)
        {
            switch (action)
            {
                case WindowOptionsAction.Back:
                    // Close this window and go back to main
                    Close();
                    WindowMain.ShowWindow();
                    break;
            }

        } // HandleUserAction

        private void ShowRandomNumber()
        {
            int randomNumber = UnityEngine.Random.Range(1, 10);
            Debug.Log($">>>> RandomNumber: {randomNumber}");

        } // ShowRandomNumber

        void OnDestroy()
        {
            MyToolName.Close(WindowType.Options);
            // Unsubscribe Events
            _view.OnApplySettingsButtonClick -= ShowRandomNumber;

        } // OnDestroy

    } // End of class

} // End of namespace