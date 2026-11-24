using UnityEngine;

public class RandomMovement : MonoBehaviour
{
    public float speed = 3f;
    public float rotationSpeed = 10f;
    public float changeDirectionTime = 2f;

    private Rigidbody myRigidbody;
    private Vector3 randomDirection;
    private Vector3 movement;
    private float timer;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody>();
        if (!myRigidbody || !myRigidbody.isKinematic)
        {
            Debug.LogError(name + ": ¡El objeto debe tener un Rigidbody marcado como isKinematic!");
        }

        ChooseNewDirection();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= changeDirectionTime)
        {
            ChooseNewDirection();
            timer = 0f;
        }

        movement = randomDirection * (speed * Time.fixedDeltaTime);
    }

    void FixedUpdate()
    {
        if (myRigidbody)
        {
            myRigidbody.MovePosition(transform.position + movement);

            if (randomDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(randomDirection);
                myRigidbody.MoveRotation(Quaternion.Slerp(myRigidbody.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
            }
        }
    }

    void ChooseNewDirection()
    {
        float randomX = Random.Range(-1f, 1f);
        float randomZ = Random.Range(-1f, 1f);
        randomDirection = new Vector3(randomX, 0f, randomZ).normalized;
    }
}