using UnityEngine;

public class Coin : MonoBehaviour
{
    public string coinID;

    private void Awake()
    {
        // generates and assigns unique id if one isn't given
        if (string.IsNullOrEmpty(coinID))
        {
            coinID = System.Guid.NewGuid().ToString();
        }
    }
}
