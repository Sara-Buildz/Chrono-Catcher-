using UnityEngine;
using System.Collections.Generic; // Queue


public class PLAYER : MonoBehaviour
{
public float moveSpeed = 9f; // bullet: movement speed


private Rigidbody2D rb;
private Queue<float> inputQueue = new Queue<float>(); // bullet: QUEUE for inputs
private int maxStoredInputs = 10;


void Start()
{
rb = GetComponent<Rigidbody2D>();
if (!rb) { Debug.LogError("Missing Rigidbody2D"); enabled = false; }
}


void Update()
{
float horizontal = Input.GetAxis("Horizontal"); // bullet: get movement input


inputQueue.Enqueue(horizontal); // bullet: add input to QUEUE
if (inputQueue.Count > maxStoredInputs) inputQueue.Dequeue(); // bullet: keep queue small


Vector2 vel = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y); // bullet: apply movement
rb.linearVelocity = vel;
}
}
