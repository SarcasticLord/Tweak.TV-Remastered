using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UsernameInput : MonoBehaviour
{
    public static UsernameInput Instance;
    public static string playerInput = "";
    private string ogURL = "";

    public TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI username;    

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            playerInput = PlayerPrefs.GetString("PlayerInput", "");

            SceneManager.sceneLoaded += OnSceneLoaded;

        } else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        UpdateInputField();
        UpdateURLBars();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ogURL = "";
        UpdateInputField();
        UpdateURLBars();
    }

    private void UpdateInputField()
    {
        GameObject inputObject = GameObject.FindGameObjectWithTag("UsernameInput");

        if(inputObject != null)
        {
            inputField = inputObject.GetComponent<TMP_InputField>();
            inputField.text = playerInput;
        }

        if(username != null)
        {
            username.text = playerInput;
        }
    }
    public void SaveInput()
    {
        playerInput = inputField.text;
        PlayerPrefs.SetString("PlayerInput", playerInput);
        Debug.Log("new username: " + playerInput);
        PlayerPrefs.Save();

        if (username != null)
        {
            username.text = playerInput;
        }

        UpdateURLBars();

    }

    private void UpdateURLBars()
    {
        GameObject urls = GameObject.FindGameObjectWithTag("URLBar");

        if (urls != null)
        {
            TextMeshProUGUI urlText = urls.GetComponent<TextMeshProUGUI>();

            if(urlText != null)
            {
                if(ogURL == "")
                {
                    ogURL = urlText.text;
                }
                urlText.text = ogURL + playerInput;
            }
        }
    }


}
