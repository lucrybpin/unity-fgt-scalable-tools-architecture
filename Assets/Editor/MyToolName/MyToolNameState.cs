using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MyCompany.Tools.MyToolName
{
    /// <summary>
    /// Represents the current state of your tool. 
    /// Here you want to store information you want to persist
    /// or is needed by different scopes
    /// </summary>
    public class MyToolNameState
    {
        public Dictionary<WindowType, EditorWindow> VisibleWindows;

    } // End of class

} // End of namespace
