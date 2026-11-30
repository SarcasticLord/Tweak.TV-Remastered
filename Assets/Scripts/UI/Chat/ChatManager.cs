using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class ChatManager : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] protected GameObject messagePrefab;
    public Transform messageContainer;
    [SerializeField] protected int maxMessages = 3;
    [SerializeField] protected TextMeshProUGUI chatMode;


    [Header("Super Chat")]
    [SerializeField] protected bool isSuperChat;
    [SerializeField] protected string modName;

    [Header("Data")]
    [SerializeField] protected ChatUsernames usernames;
    //Put casual chat messages here
    [SerializeField] protected ChatMessage[] statePool;
    //Put reactionary chat messages here
    [SerializeField] protected ChatMessage[] reactionPool;


    private static readonly string[] colors = 
        { "#DB0909", "#DB8E09", "#B1D709", "#2FD709", "#09B1D7", "#8443E5", "#E543E5" };  //Red, Orange, Yellow, Green, Blue, Purple, Pink


    private class PooledMessage
    {
        public GameObject go;
        public TextMeshProUGUI text;
    }
    private readonly List<PooledMessage> freeMessages = new List<PooledMessage>();
    private readonly Queue<PooledMessage> activeMessages = new Queue<PooledMessage>();

    private ChatMessage currentState;
    private ChatMessage currentReaction;

    private int poolIndex = -1;
    private Coroutine chatRoutine;
    private Coroutine revertRoutine;
    private int basePoolIndex = -1; // pool to return to after a temporary reaction

    //Reactions playing take priority over game state messages
    private ChatMessage ActivePool => currentReaction != null ? currentReaction : currentState;

    void Awake()
    {
        // Visible messages plus one spare
        for (int i = 0; i < maxMessages + 1; i++)
            freeMessages.Add(CreatePooledMessage());
    }

    void OnEnable()
    {
        // Coroutines stop when the object is disabled, so restart the loop if we were already running
        if (ActivePool != null)
            RestartLoop();
    }

    void OnDisable()
    {
        chatRoutine = null;
    }

    void Start()
    {
        if (statePool != null && statePool.Length > 0)
            SetGameState(statePool[0]);
    }

    // ---------- Pool handling ----------

    private PooledMessage CreatePooledMessage()
    {
        GameObject go = Instantiate(messagePrefab);
        go.transform.SetParent(messageContainer, false); // keep prefab's local scale/position
        go.SetActive(false);

        return new PooledMessage
        {
            go = go,
            text = go.GetComponentInChildren<TextMeshProUGUI>(true)
        };
    }

    private PooledMessage GetMessageSlot()
    {
        // Full: recycle the oldest visible message
        if (activeMessages.Count >= maxMessages)
            return activeMessages.Dequeue();

        // Otherwise take a spare
        if (freeMessages.Count > 0)
        {
            int last = freeMessages.Count - 1;
            PooledMessage msg = freeMessages[last];
            freeMessages.RemoveAt(last);
            return msg;
        }

        // Only reached if maxMessages was raised at runtime
        return CreatePooledMessage();
    }

    public void AddMessage(string newMessage)
    {
        if (messagePrefab == null) return;

        string finalText = isSuperChat ? $"{modName}: {newMessage}" : newMessage;

        PooledMessage msg = GetMessageSlot();
        msg.text.text = finalText;
        msg.go.transform.SetAsLastSibling(); // newest at the bottom of the layout group
        msg.go.SetActive(true);

        activeMessages.Enqueue(msg);

        // If maxMessages was lowered at runtime, retire the extras
        while (activeMessages.Count > maxMessages)
        {
            PooledMessage old = activeMessages.Dequeue();
            old.go.SetActive(false);
            freeMessages.Add(old);
        }
    }



    // ----- Public API for other scripts -----
    // Set the overall mood of chat. If a reaction is playing, the new state takes over when it ends.
    public void SetGameState(ChatMessage pool)
    {
        if (pool == null) return;

        currentState = pool;

        if (currentReaction == null)
            RestartLoop();
        else
            UpdateLabel();
    }

    public bool SetGameState(string modeName)
    {
        ChatMessage pool = FindPool(statePool, modeName);
        if (pool == null)
        {
            Debug.LogWarning($"ChatManager: no game state pool with mode name \"{modeName}\".", this);
            return false;
        }

        SetGameState(pool);
        return true;
    }

    // Debug / button hook: step through the game state pools
    public void CycleChatSource()
    {
        if (statePool == null || statePool.Length == 0) return;

        int index = System.Array.IndexOf(statePool, currentState); // -1 if none yet, which wraps to 0
        SetGameState(statePool[(index + 1) % statePool.Length]);
    }

    // ---------- Public API: reactions ----------

    // Play a reaction pool for a while, then go back to the current game state
    public void PlayReaction(ChatMessage pool, float duration)
    {
        if (pool == null) return;

        bool alreadyPlaying = currentReaction == pool;
        currentReaction = pool;

        // Every call (re)starts the countdown, so a streak of events keeps the reaction going
        if (revertRoutine != null) StopCoroutine(revertRoutine);
        revertRoutine = StartCoroutine(RevertAfter(duration));

        // Only restart the chat loop when the reaction actually changes, otherwise repeated calls would flood chat
        if (!alreadyPlaying)
            RestartLoop();
    }
    // Play a reaction specified by a string for a while, then go back to the current game state
    public bool PlayReaction(string modeName, float duration)
    {
        ChatMessage pool = FindPool(reactionPool, modeName);
        if (pool == null)
        {
            Debug.LogWarning($"ChatManager: no reaction pool with mode name \"{modeName}\".", this);
            return false;
        }

        PlayReaction(pool, duration);
        return true;
    }

    // End any reaction immediately and return to the game state
    public void EndReaction()
    {
        if (revertRoutine != null) StopCoroutine(revertRoutine);
        revertRoutine = null;

        if (currentReaction != null)
        {
            currentReaction = null;
            RestartLoop();
        }
    }

    // ---------- Internals ----------

    private IEnumerator RevertAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        // Always back to the game state, never to whatever reaction came before
        revertRoutine = null;
        currentReaction = null;
        RestartLoop();
    }

    private void RestartLoop()
    {
        ChatMessage pool = ActivePool;
        if (pool == null) return;

        UpdateLabel();

        // Stop only the chat loop, not every coroutine on this object
        if (chatRoutine != null)
            StopCoroutine(chatRoutine);

        chatRoutine = StartCoroutine(ChatLoop(pool));
    }

    private void UpdateLabel()
    {
        if (chatMode == null || currentState == null) return;

        chatMode.text = currentReaction != null
            ? $"Chat mode: {currentState.modeName} + {currentReaction.modeName}"
            : $"Chat mode: {currentState.modeName}";
    }

    private ChatMessage FindPool(ChatMessage[] pools, string modeName)
    {
        if (pools == null) return null;

        for (int i = 0; i < pools.Length; i++)
        {
            if (pools[i] != null &&
                string.Equals(pools[i].modeName, modeName, System.StringComparison.OrdinalIgnoreCase))
                return pools[i];
        }
        return null;
    }


    // ---------- Fake chat loop ----------

    private IEnumerator ChatLoop(ChatMessage pool)
    {
        while (true)
        {
            string username = usernames != null ? usernames.GetRandomName().Trim() : "anon";
            string message = pool.GetRandomMessage().Trim();

            if (!string.IsNullOrEmpty(message))
                AddMessage(FormatMessage(username, message));

            yield return new WaitForSeconds(pool.GetRandomDelay());
        }
    }

    private string FormatMessage(string username, string message)
    {
        // Stable color per username, like real chats
        int colorIndex = (username.GetHashCode() & 0x7FFFFFFF) % colors.Length;
        return $"<color={colors[colorIndex]}>{username}</color>: {message}";
    }
}