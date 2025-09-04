using System;
using UnityEditor;
using UnityEngine;

namespace MyCompany.Tools.MyToolName
{
    /// <summary>
    /// Display logic for Windows Options
    /// </summary>
    public class WindowOptionsView
    {
        // Constants
        const float LINE_HEIGHT = 30f;

        // Class Variables
        WindowOptions _window;

        // Events
        public event Action OnApplySettingsButtonClick;

        // Ctor
        public WindowOptionsView(WindowOptions window)
        {
            _window = window;

        } // WindowOptionsState

        public void Draw(ref WindowOptionsState state)
        {
            GUILayout.Space(10);

            // Simple text field
            state.WindowTitle = GUILayout.TextField(state.WindowTitle);

            // Simple toggle
            state.IsEnabled = GUILayout.Toggle(state.IsEnabled, " Enable Window");

            // Simple button
            if (GUILayout.Button("Apply Settings"))
            {
                OnApplySettingsButtonClick?.Invoke();
            }

            GUILayout.Space(10);

            DrawImageFromResources("Images/logo_creative_commons", 250, 60);

            DrawFooter();

        } // Draw

        void DrawImageFromResources(string resourcePath, float width = 64, float height = 64)
        {
            Texture2D image = Resources.Load<Texture2D>(resourcePath);
            if (image != null)
            {
                Rect rect = GUILayoutUtility.GetRect(width, height);
                float centeredX = (rect.width - width) * 0.5f;
                GUI.DrawTexture(new Rect(centeredX, rect.y, width, height), image);
            }
            else
            {
                Debug.LogWarning($"Image not found in Resources: {resourcePath}");
            }

        } // DrawImageFromResources

        void DrawFooter()
        {
            var hintStyle = new GUIStyle(EditorStyles.centeredGreyMiniLabel)
            {
                fontSize    = 9,
                alignment   = TextAnchor.MiddleCenter
            };

            EditorGUILayout.LabelField("Esc: Close", hintStyle);

        } // DrawFooter
    
    } // End of class

} // End of namespace