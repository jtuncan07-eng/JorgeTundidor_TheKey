using UnityEngine;
using UnityEngine.UI;

public class Player_Controller : MonoBehaviour
{
    public float speed = 10f;
    private CharacterController CController;
    float horizontalMove;
    float verticalMove;
    public float verticalSpeed = 1f    ;
    public Game_Manager manager;
    public float gravity = -9.81f;
    public void Start()
    {
        CController = GetComponent<CharacterController>();
    }
    public void Update()
    {
        horizontalMove = Input.GetAxis("Horizontal");
        verticalMove = Input.GetAxis("Vertical");
        if (CController.isGrounded == true)
        {
            verticalSpeed = 0;
            if (Input.GetKeyDown(KeyCode.Space))
            {
                verticalSpeed = 3f;
            }
        }
        verticalSpeed += gravity * Time.deltaTime;
        Vector3 direction = new Vector3(horizontalMove, verticalSpeed, verticalMove);
        CController.Move(direction * speed * Time.deltaTime);
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "coin")
        {
            manager.coins++;
            Destroy(hit.gameObject);
            if (manager.coins < manager.collectable.transform.childCount)
            {
                manager.collectable.transform.GetChild(manager.coins).GetComponent<Image>().color = Color.white;
            }
        }
    }
}
