using UnityEngine;
using UnityEngine.InputSystem;
public class InputHandler : MonoBehaviour
{
    void OnEnable()
    {
        // Subscribe to the text input event
        Keyboard.current.onTextInput += OnTextInput;
    }

    void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        Keyboard.current.onTextInput -= OnTextInput;
    }
    void OnTextInput(char c) 
    {
        Debug.Log("Received character input:");
        Debug.Log(c);
    } 
}
