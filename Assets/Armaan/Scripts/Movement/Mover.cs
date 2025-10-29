using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class Mover : MonoBehaviour
{
    public Key forwardKeyCode = Key.W;
    public Key backwardKeyCode = Key.S;
    public Key leftKeyCode = Key.A;
    public Key rightKeyCode = Key.D;

    public float speed = 10;
    public bool isMoving = false;

    // assign your walking AudioSource here (loop = true, clip = your walk sound)
    public AudioSource walkAudio;

    private KeyControl forwardKey;
    private KeyControl backwardKey;
    public KeyControl leftKey;
    public KeyControl rightKey;

    private Rigidbody rb;

    void Start()
    {
        forwardKey = Keyboard.current[forwardKeyCode];
        backwardKey = Keyboard.current[backwardKeyCode];
        leftKey = Keyboard.current[leftKeyCode];
        rightKey = Keyboard.current[rightKeyCode];

        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        isMoving = false;
        Vector3 moveDirection = Vector3.zero;

        if (forwardKey?.isPressed == true)
        {
            moveDirection += transform.forward; isMoving = true;
        }
        if (backwardKey?.isPressed == true)
        {
            moveDirection += -transform.forward; isMoving = true;
        }
        if (leftKey?.isPressed == true)
        {
            moveDirection += -transform.right; isMoving = true;
        }
        if (rightKey?.isPressed == true)
        {
            moveDirection += transform.right; isMoving = true;
        }

        if (moveDirection != Vector3.zero)
        {
            Vector3 v = moveDirection.normalized * speed;
            rb.linearVelocity = new Vector3(v.x, rb.linearVelocity.y, v.z);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }

        // —— walking audio control —— 
        if (walkAudio)
        {
            if (isMoving)
            {
                if (!walkAudio.isPlaying) walkAudio.Play();
            }
            else
            {
                if (walkAudio.isPlaying) walkAudio.Stop();
            }
        }
    }

    public Vector3 CurrentMoveDirection =>
        isMoving ? rb.linearVelocity.normalized : Vector3.zero;
}
