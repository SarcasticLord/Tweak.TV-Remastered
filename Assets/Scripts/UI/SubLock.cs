using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class SubLock : MonoBehaviour
{
    [SerializeField] private int subCost;
    [SerializeField] private string cheatCode = "UNLOCKSUBS";

    private TextMeshProUGUI lockTextbox;
    private string typedBuffer = string.Empty;
    private bool isSubscribed;

    private void Awake()
    {
        if (GameController.subscriberCount >= subCost)
        {
            Destroy(gameObject);
            return;
        }

        lockTextbox = GetComponentInChildren<TextMeshProUGUI>();
        UpdateLockText();
    }

    private void OnEnable()
    {
        SubscribeToTextInput();
    }

    private void OnDisable()
    {
        UnsubscribeFromTextInput();
    }

    private void SubscribeToTextInput()
    {
        if (!isSubscribed && Keyboard.current != null)
        {
            Keyboard.current.onTextInput += OnTextInput;
            isSubscribed = true;
        }
    }

    private void UnsubscribeFromTextInput()
    {
        if (isSubscribed && Keyboard.current != null)
        {
            Keyboard.current.onTextInput -= OnTextInput;
            isSubscribed = false;
        }
    }

    private void OnTextInput(char c)
    {
        if (string.IsNullOrEmpty(cheatCode))
        {
            return;
        }

        if (c == '\b') // Backspace
        {
            if (typedBuffer.Length > 0)
            {
                typedBuffer = typedBuffer.Substring(0, typedBuffer.Length - 1);
            }
            return;
        }

        if (c == '\r' || c == '\n') // Enter / Return
        {
            typedBuffer = string.Empty;
            return;
        }

        typedBuffer += char.ToUpperInvariant(c);

        if (typedBuffer.Length > cheatCode.Length)
        {
            typedBuffer = typedBuffer.Substring(typedBuffer.Length - cheatCode.Length);
        }

        if (typedBuffer == cheatCode.ToUpperInvariant())
        {
            Unlock();
        }
    }

    public void Unlock()
    {
        UnsubscribeFromTextInput();
        Destroy(gameObject);
    }

    private void UpdateLockText()
    {
        if (lockTextbox != null)
        {
            lockTextbox.text = "LOCKED\nSUBS: " + GameController.subscriberCount + "/" + subCost;
        }
    }
}