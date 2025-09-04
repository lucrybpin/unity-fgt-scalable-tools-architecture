# Unity Scalable Tools Architecture

A robust and scalable architecture for creating Unity Editor tools with clean separation of concerns, maintainable code structure, and consistent patterns.

## 🏗️ Architecture Overview

This architecture follows the **Model-View-Controller (MVC)** pattern adapted for Unity Editor windows, providing:

- **Separation of Concerns**: Each component has a single responsibility
- **Scalability**: Easy to add new windows and features
- **Maintainability**: Clear structure makes code easy to understand and modify
- **Consistency**: Standardized patterns across all windows
- **Input Management**: Centralized input handling with action mapping

## 📁 Project Structure

```
MyToolName/
├── MyToolName.cs              # Entry point and global manager
├── MyToolNameState.cs         # Global state container
├── MyToolNameUtils.cs         # Utility functions
├── WindowType.cs              # Window type enumeration
├── Windows/
│   ├── Main/                  # Main window implementation
│   │   ├── WindowMain.cs      # Window controller
│   │   ├── WindowMainState.cs # Data model
│   │   ├── WindowMainView.cs  # UI rendering
│   │   └── WindowMainInput.cs # Input handling & actions
│   └── Options/               # Options window implementation
│       ├── WindowOptions.cs
│       ├── WindowOptionsState.cs
│       ├── WindowOptionsView.cs
│       └── WindowOptionsInput.cs
└── Resources/
    └── Images/                # Window assets and icons
```

## 🧩 Core Components

### 1. **Window Controller** (`Window[Name].cs`)
- **Purpose**: Main window class that orchestrates all components
- **Responsibilities**:
  - Window lifecycle management (creation, setup, destruction)
  - Component coordination (State, View, Input)
  - Action handling and business logic
  - Event subscription management

### 2. **State** (`Window[Name]State.cs`)
- **Purpose**: Data container for window-specific information
- **Responsibilities**:
  - Store window data and configuration
  - Maintain UI state
  - Hold user preferences and settings

### 3. **View** (`Window[Name]View.cs`)
- **Purpose**: UI rendering and display logic
- **Responsibilities**:
  - Draw GUI elements using Unity's IMGUI system
  - Handle visual feedback and styling
  - Emit events for user interactions
  - Manage UI layout and organization

### 4. **Input** (`Window[Name]Input.cs`)
- **Purpose**: Input handling and action mapping
- **Responsibilities**:
  - Convert raw input (keyboard, mouse) into semantic actions
  - Define possible user actions as enums
  - Handle input event processing
  - Provide clean action interface to the controller

### 5. **Global Manager** (`MyToolName.cs`)
- **Purpose**: Tool entry point and global coordination
- **Responsibilities**:
  - Window lifecycle management across the tool
  - Global state management
  - Menu integration
  - Cross-window communication

## 🔄 Window Lifecycle

### Step-by-Step: Creating a New Window

#### **Step 1: Define Window Type**
Add your new window type to the `WindowType` enum:

```csharp
public enum WindowType
{
    None = 0,
    Main = 1,
    Options = 2,
    YourNewWindow = 3  // Add your new window type
}
```

#### **Step 2: Create Window State**
Create `WindowYourNewWindowState.cs`:

```csharp
namespace MyCompany.Tools.MyToolName
{
    public class WindowYourNewWindowState
    {
        public string Title = "New Window";
        public bool IsVisible = true;
        public int SomeValue = 0;
        // Add your window-specific data here
    }
}
```

#### **Step 3: Create Window Actions**
Create `WindowYourNewWindowInput.cs` with action enum:

```csharp
namespace MyCompany.Tools.MyToolName
{
    public enum WindowYourNewWindowAction
    {
        None,
        Save,
        Cancel,
        Apply
    }

    public class WindowYourNewWindowInput
    {
        public WindowYourNewWindowAction Handle(Event e)
        {
            WindowYourNewWindowAction action = WindowYourNewWindowAction.None;

            if (e.type != EventType.KeyDown)
                return action;

            switch (e.keyCode)
            {
                case KeyCode.S:
                    if (e.control) // Ctrl+S
                        action = WindowYourNewWindowAction.Save;
                    break;
                case KeyCode.Escape:
                    action = WindowYourNewWindowAction.Cancel;
                    break;
                case KeyCode.Return:
                    action = WindowYourNewWindowAction.Apply;
                    break;
            }

            if (action != WindowYourNewWindowAction.None)
                e.Use();

            return action;
        }
    }
}
```

#### **Step 4: Create Window View**
Create `WindowYourNewWindowView.cs`:

```csharp
namespace MyCompany.Tools.MyToolName
{
    public class WindowYourNewWindowView
    {
        WindowYourNewWindow _window;
        
        // Events
        public event Action OnSaveButtonClick;
        public event Action OnCancelButtonClick;

        public WindowYourNewWindowView(WindowYourNewWindow window)
        {
            _window = window;
        }

        public void Draw(ref WindowYourNewWindowState state)
        {
            GUILayout.Space(10);
            
            // Draw your UI elements here
            state.Title = GUILayout.TextField(state.Title);
            state.IsVisible = GUILayout.Toggle(state.IsVisible, "Visible");
            
            GUILayout.Space(10);
            
            // Buttons
            if (GUILayout.Button("Save"))
                OnSaveButtonClick?.Invoke();
                
            if (GUILayout.Button("Cancel"))
                OnCancelButtonClick?.Invoke();
        }
    }
}
```

#### **Step 5: Create Window Controller**
Create `WindowYourNewWindow.cs`:

```csharp
namespace MyCompany.Tools.MyToolName
{
    public class WindowYourNewWindow : EditorWindow
    {
        // Components
        WindowYourNewWindow _window;
        WindowYourNewWindowState _state;
        WindowYourNewWindowView _view;
        WindowYourNewWindowInput _input;

        public static EditorWindow ShowWindow()
        {
            WindowYourNewWindow window = GetWindow<WindowYourNewWindow>();
            
            // Configure window
            window.titleContent = new GUIContent("Your New Window");
            window.minSize = new Vector2(400, 300);
            window.position = MyToolNameUtils.GetWindowCenterPosition(window);
            window._window = window;

            // Setup components
            window.Setup(window);

            // Show and register
            window.ShowUtility();
            MyToolName.AddVisibleWindow(WindowType.YourNewWindow, window);
            MyToolName.Focus(WindowType.YourNewWindow);

            return window;
        }

        void Setup(WindowYourNewWindow window)
        {
            // Initialize state
            _state = new WindowYourNewWindowState();

            // Initialize view and input
            _view = new WindowYourNewWindowView(window);
            _input = new WindowYourNewWindowInput();

            // Subscribe to events
            _view.OnSaveButtonClick += OnSaveButtonClick;
            _view.OnCancelButtonClick += OnCancelButtonClick;
        }

        void OnGUI()
        {
            // Handle input and convert to actions
            WindowYourNewWindowAction action = _input.Handle(Event.current);
            HandleUserAction(action);
            
            // Draw the view
            _view.Draw(ref _state);
        }

        void HandleUserAction(WindowYourNewWindowAction action)
        {
            switch (action)
            {
                case WindowYourNewWindowAction.Save:
                    SaveSettings();
                    break;
                case WindowYourNewWindowAction.Cancel:
                    Close();
                    break;
                case WindowYourNewWindowAction.Apply:
                    ApplySettings();
                    break;
            }
        }

        void OnSaveButtonClick()
        {
            SaveSettings();
        }

        void OnCancelButtonClick()
        {
            Close();
        }

        void SaveSettings()
        {
            // Implement save logic
            Debug.Log("Settings saved!");
        }

        void ApplySettings()
        {
            // Implement apply logic
            Debug.Log("Settings applied!");
        }

        void OnDestroy()
        {
            MyToolName.Close(WindowType.YourNewWindow);
            
            // Unsubscribe from events
            _view.OnSaveButtonClick -= OnSaveButtonClick;
            _view.OnCancelButtonClick -= OnCancelButtonClick;
        }
    }
}
```

#### **Step 6: Add Menu Integration**
Add a menu item to open your new window in `MyToolName.cs`:

```csharp
[MenuItem("Tools/Your Tool/Open New Window")]
public static void ShowYourNewWindow()
{
    WindowYourNewWindow.ShowWindow();
}
```

## 🔄 Data Flow

### Input Processing Flow
1. **User Input** → Raw keyboard/mouse events
2. **Input Handler** → Converts to semantic actions
3. **Window Controller** → Processes actions and updates state
4. **View** → Renders UI based on current state

### Event Flow
1. **View Events** → User interactions (button clicks, etc.)
2. **Window Controller** → Handles events and updates state
3. **State Changes** → Trigger UI updates in next frame

## 🎯 Key Benefits

### **Separation of Concerns**
- **Controller**: Business logic and coordination
- **View**: Pure UI rendering
- **State**: Data management
- **Input**: Input abstraction

### **Scalability**
- Easy to add new windows following the same pattern
- Consistent structure across all windows
- Reusable components and utilities

### **Maintainability**
- Clear responsibilities for each component
- Standardized naming conventions
- Easy to locate and modify specific functionality

### **Input Management**
- Centralized input handling
- Semantic action mapping
- Consistent keyboard shortcuts across windows

## 🛠️ Best Practices

### **Naming Conventions**
- Use descriptive names: `WindowMain`, `WindowOptions`
- Follow the pattern: `Window[Name][Component]`
- Keep action enums simple and semantic

### **State Management**
- Keep state classes simple data containers
- Use `ref` parameters when passing state to views
- Initialize state with sensible defaults

### **Event Handling**
- Always unsubscribe from events in `OnDestroy()`
- Use events for loose coupling between components
- Keep event handlers simple and focused

### **Input Handling**
- Always call `e.Use()` when handling input
- Check `EventType.KeyDown` for keyboard input
- Return `None` action when input is not handled

### **Window Lifecycle**
- Always register windows with the global manager
- Set appropriate window sizes and positions
- Clean up resources in `OnDestroy()`

## 🚀 Getting Started

1. **Copy the template structure** to your project
2. **Rename** `MyToolName` to your tool's name
3. **Update namespaces** to match your project
4. **Customize** the main window for your needs
5. **Add new windows** following the step-by-step guide
6. **Extend** with your specific functionality

## 📝 Example Usage

The architecture includes two example windows:

- **Main Window**: Demonstrates basic window structure and navigation
- **Options Window**: Shows form elements, state management, and image loading

Both windows showcase:
- Keyboard shortcuts (Enter, Escape, BackQuote)
- Button interactions
- State persistence
- Cross-window communication
- Resource loading

## 🔧 Customization

### **Adding Global State**
Extend `MyToolNameState` to include tool-wide data:

```csharp
public class MyToolNameState
{
    public Dictionary<WindowType, EditorWindow> VisibleWindows;
    public string GlobalSetting = "default";
    public bool ToolEnabled = true;
}
```

### **Adding Utilities**
Extend `MyToolNameUtils` with common functions:

```csharp
public static class MyToolNameUtils
{
    public static void SaveSettings(string key, object value) { /* ... */ }
    public static T LoadSettings<T>(string key, T defaultValue) { /* ... */ }
    public static void ShowNotification(string message) { /* ... */ }
}
```

### **Window Positioning**
Use utility functions for consistent window placement:

```csharp
// Center window
window.position = MyToolNameUtils.GetWindowCenterPosition(window);

// Position relative to another window
window.position = MyToolNameUtils.GetSidePosition(window, parentWindow, right: true);
```

## 📝 License

This project is licensed under the MIT License - see the LICENSE.md file for details.

