using UnityEngine;

[RequireComponent(typeof(HingeJoint))]
public class DoorController : MonoBehaviour
{
    HingeJoint hinge;
    public AudioSource doorAudio;

    static public int enemiesKilled;

    bool played = false;

    public bool doorFinal = false;

    void Start()
    {
        hinge = GetComponent<HingeJoint>();
        var motor = hinge.motor;
        motor.targetVelocity = 0;
        motor.force = 0;
        hinge.motor = motor;
        hinge.useMotor = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !doorFinal)
            OpenDoor();
        else
        {
            print(enemiesKilled);
            if (doorFinal && enemiesKilled >= 17)
            {
                OpenDoor();
            }
        }
    }

    public void OpenDoor()
    {
        // play door sound
        if (doorAudio != null && !played)
        {
            doorAudio.Play();
            played = !played;
        }


        hinge.useMotor = true;
        var motor = hinge.motor;
        motor.targetVelocity = 100;
        motor.force = 1000;
        hinge.motor = motor;

    }
}
