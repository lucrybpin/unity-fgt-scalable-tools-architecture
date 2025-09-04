using System;
using UnityEditor;
using UnityEngine;

namespace MyCompany.Tools.MyToolName
{
    /// <summary>
    /// Display logic for Windows Main
    /// </summary>
    public class WindowMainView
    {
        // Constants

        // Class Variables
        WindowMain _window;

        // Events
        public event Action OnButtonClick;

        // Ctor
        public WindowMainView(WindowMain window)
        {
            _window = window;

        } // WindowMainView

        public void Draw(ref WindowMainState state)
        {
            GUILayout.Space(10);
            DrawButtonField();
            GUILayout.Space(10);
            DrawFooter();

        } // Draw

        void DrawButtonField()
        {
            GUIStyle bigButtonStyle = new GUIStyle(EditorStyles.miniButton)
            {
                fontSize = 12,
                fixedHeight = 35,
                alignment = TextAnchor.MiddleCenter,
                margin = new RectOffset(5, 5, 5, 5)
            };

            if (GUILayout.Button("open options", bigButtonStyle, GUILayout.ExpandWidth(true)))
            {
                OnButtonClick?.Invoke();
            }

        } // DrawSearchField

        void DrawFooter()
        {
            var hintStyle = new GUIStyle(EditorStyles.centeredGreyMiniLabel)
            {
                fontSize    = 9,
                alignment   = TextAnchor.MiddleCenter
            };

            EditorGUILayout.LabelField("Enter: Options • Esc: Close • `: Close All", hintStyle);

        } // DrawFooter
    
    } // End of class

} // End of namespace