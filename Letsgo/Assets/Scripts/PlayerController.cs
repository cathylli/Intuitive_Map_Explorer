using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;


public class PlayerController : MonoBehaviour
{

    private Vector2 movement;
    private Rigidbody rigidbody;
    private int count;

    public float speed = 20;
    public TextMeshProUGUI countText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();

        
    }

  private void FixedUpdate()
  {
    Vector3 move = new Vector3(movement.x, 0, movement.y);
    rigidbody.AddForce(move * Time.fixedDeltaTime * speed);


  }
    private void OnMove(InputValue input)
    {
        Debug.Log(input.Get<Vector2>().x);
        movement = input.Get<Vector2>();
    }
    void SetCountText() 
   {
       countText.text =  "Count: " + count.ToString();
   }

    public void OnTriggerEnter(Collider other)
    {
      if (other.gameObject.CompareTag("item"))
    {
      other.gameObject.SetActive(false);
      count = count + 1;
      SetCountText();

    }
    }
}
