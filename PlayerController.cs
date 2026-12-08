using UnityEngine;
using TMPro;


public class PlayerController : MonoBehaviour
{
    private Rigidbody PlayerRB;
    public TextMeshProUGUI guiDisplay;
    // private Animator PlayerAnim;
    public bool gameOver = false;
    public bool isOnGround = true;
    public float jumpForce;
    public float gravityModifier;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Time.timeScale = 1f;
        PlayerRB = GetComponent<Rigidbody>();
       // PlayerAnim = GetComponent<Animator>();
        PlayerRB.AddForce(Vector3.up * 500 );
        Physics.gravity *= gravityModifier;

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && isOnGround && gameOver==false)
        {
            PlayerRB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse );

            isOnGround = false;

        }
        
    }

    
        public void OnCollisionEnter(Collision collision){
        //isOnGround = true;
        
        if (collision.gameObject.CompareTag("Ground"))
        {

            isOnGround = true;
        }
        
        if (collision.gameObject.CompareTag("Crate"))
        {
            gameOver = true;
            Time.timeScale = 0f;
            //Destroy(gameObject);
            Debug.Log(guiDisplay);
            guiDisplay.text = "Game Over!";
        }
    }
}
