using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    public int coinCount;
    public Text coinText;
    public GameObject door;
    

    // Update is called once per frame
    void Update()
    {
        coinText.text = "Coins: " + coinCount.ToString();
        if(coinCount >= 21)
        {
            Destroy(door);
        }
    }
}
