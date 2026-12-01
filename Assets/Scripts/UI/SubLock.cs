using TMPro;
using UnityEngine;

public class SubLock : MonoBehaviour
{
    [SerializeField] private int subCost;
    private TextMeshProUGUI lockTextbox;

    private void Awake()
    {
        

        if(GameController.subscriberCount >= subCost)
        {
            Destroy(gameObject);
        }
        else
        {
            lockTextbox = gameObject.GetComponentInChildren<TextMeshProUGUI>();
            lockTextbox.text = "LOCKED\nSUBS: " + GameController.subscriberCount + "/" + subCost;    
        }
    }
}
