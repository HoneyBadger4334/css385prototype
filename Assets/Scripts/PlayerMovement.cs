using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;

    [SerializeField] private int speed;
    private Rigidbody2D body;
    private Animator anim;
    private bool grounded;

    public CoinManager coinmanager1;

    //win condition
    public Text WINTEXT;

    private void Awake()
    {
        
         if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }


        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }


    //basic jump implementation
    private void Jump()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, speed);
        grounded = false;
        anim.SetTrigger("jump");
    }

    //prevent infinite jumps
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Ground")
        {
            grounded = true;
        }
    }


    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);
        //player face right
        if (horizontalInput > 0.01f)
        {
            transform.localScale = Vector3.one;
        } //player face left
        else if (horizontalInput < -0.01f) 
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (Input.GetKey(KeyCode.Space) && grounded)
        {
            Jump();
        }
        // set animator parameters
        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("grounded", grounded);


        // TEST SAVE/LOAD KEYS
        if (Input.GetKeyDown(KeyCode.F5))
            SaveSystem.Save();
        if (Input.GetKeyDown(KeyCode.F9))
            SaveSystem.Load();
    }

    // increment coin count and destroy it
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            Coin coin = other.GetComponent<Coin>();
            if (coin != null)
            {
                // add the coin’s id to the list of collected coins
                SaveSystem.AddCollectedCoin(coin.coinID);
            }

            Destroy(other.gameObject);
            coinmanager1.coinCount++;
        }
        //win condition
        if(other.tag == "Win")
        {
            WINTEXT.gameObject.SetActive(true);
        }
    }


    #region Save and Load
    public void Save(ref PlayerSaveData data)
    {
        data.Position = transform.position;
    }
    public void Load(PlayerSaveData data)
    {
        transform.position = data.Position;
    }
    #endregion
}

[System.Serializable]
public struct PlayerSaveData
{
    public Vector3 Position;
}