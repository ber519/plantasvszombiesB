using UnityEngine;

public class Lawnmower : MonoBehaviour
{
    [SerializeField]
    private string tagToCheck = "zombie";
    [SerializeField]
    private float moveSpeed = 5f;
    private bool isRunning = false;
    private void Update ()
    {
        if (isRunning)
        {
            transform.Translate(Vector3.forward * Time.deltaTime);
        }
    }
    private void OnTriggerEnter (Collider other)
    {
        if (other.CompareTag(tagToCheck))
        {
            if (other.TryGetComponent<Health>(out Health health))
            {
                health.Die();
                isRunning = true;
            }
        }
    }
}
