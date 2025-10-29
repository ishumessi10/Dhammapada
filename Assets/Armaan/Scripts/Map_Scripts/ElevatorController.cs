using UnityEngine;
using System.Collections;

public class ElevatorController : MonoBehaviour
{
    [Header("Hook up your elevator here")]
    [SerializeField] private Transform elevator;

    [Header("Y-positions")]
    [SerializeField] private float upperY = 0f;
    [SerializeField] private float lowerY = -30f;

    [Header("How fast?")]
    [SerializeField] private float speed = 5f;

    public bool isDown = false;
    bool isMoving = false;

    private void OnTriggerEnter(Collider other)
    {
        print("Entered");
        if (isMoving) return;               // already running? ignore
        if (!other.CompareTag("Player")) return;  // only react to Player

        // figure out which way we go this time
        float targetY = isDown ? upperY : lowerY;
        StartCoroutine(MoveElevator(targetY));
    }

    private IEnumerator MoveElevator(float targetY)
    {
        isMoving = true;

        Vector3 start = elevator.position;
        Vector3 end = new Vector3(start.x, targetY, start.z);

        // slide until we hit the target
        while (Vector3.Distance(elevator.position, end) > 0.01f)
        {
            elevator.position = Vector3.MoveTowards(
                elevator.position,
                end,
                speed * Time.deltaTime
            );
            yield return null;
        }

        // snap exactly into place
        elevator.position = end;
        isDown = !isDown;  // flip for next time
        isMoving = false;
    }
}
