using UnityEditor;
using UnityEngine;

namespace MyCompany.Tools.MyToolName
{
    public static class MyToolNameUtils
    {
        public static Rect GetWindowCenterPosition(EditorWindow window)
        {
            Rect editorWindow = EditorGUIUtility.GetMainWindowPosition(); // Unity Editor Window

            return new Rect(
                editorWindow.x + (editorWindow.width - window.position.width) * 0.5f,
                editorWindow.y + (editorWindow.height - window.position.height) * 0.5f,
                window.position.width,
                window.position.height
            );

        } // GetWindowCenterPosition

        public static Rect GetSidePosition(EditorWindow window, EditorWindow parentWindow, bool right = true)
        {
            Rect rect = window.position;
            Rect parentRect = parentWindow.position;

            if (right)
            {
                rect.x = parentRect.x + parentRect.width + 7;
                rect.y = parentRect.y;
            }
            else
            {
                rect.x = parentRect.x - rect.width - 7;
                rect.y = parentRect.y;
            }

            return rect;

        } // GetSidePosition

    } // End of class

} // End of namespace