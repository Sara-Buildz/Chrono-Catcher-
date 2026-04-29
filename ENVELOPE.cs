using UnityEngine;
using System.Collections.Generic; // Stack


public class Envelope : MonoBehaviour
{
public float fallSpeed = 3.5f; // bullet: current falling speed


private Stack<float> speedHistory = new Stack<float>(); // bullet: LIFO speed history


void Update()
{
speedHistory.Push(fallSpeed); // bullet: store latest speed
if (speedHistory.Count > 20) speedHistory.Pop(); // bullet: prevent infinite growth


transform.position += Vector3.down * fallSpeed * Time.deltaTime; // bullet: apply fall


if (Camera.main != null)
{
if (Camera.main.WorldToViewportPoint(transform.position).y < -0.1f)
Destroy(gameObject); // bullet: delete when off-screen
}
}


void OnTriggerEnter2D(Collider2D other)
{
if (other.CompareTag("Player"))
{
GAMEMANAGER.Instance?.AddEnvelopeCount(); // bullet: count letter collected
Destroy(gameObject); // bullet: destroy on catch
}
}
}

