using UnityEngine;

// Sends cars down the road towards the player, in random lanes.
public class OncomingTraffic : MonoBehaviour
{
    public GameObject[] vehiclePrefabs;
    public float spawnAhead = 140f;
    public float roadEndZ = 480f;
    public float minInterval = 2.2f;
    public float maxInterval = 4f;
    public float[] lanes = { -5.5f, 5.5f };

    private float timer = 2f;

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = Random.Range(minInterval, maxInterval);

        var player = FindAnyObjectByType<PlayerController>();
        float z = Mathf.Min(player.transform.position.z + spawnAhead, roadEndZ);
        if (z - player.transform.position.z < 40f) return; // too close to the finish to be fair

        var prefab = vehiclePrefabs[Random.Range(0, vehiclePrefabs.Length)];
        var position = new Vector3(lanes[Random.Range(0, lanes.Length)], 0f, z);
        var car = Instantiate(prefab, position, Quaternion.Euler(0f, 180f, 0f));
        car.transform.localScale = Vector3.one * 1.6f;
        car.AddComponent<OncomingCar>();
    }
}

// Moves one oncoming car and removes it once it is behind the player.
public class OncomingCar : MonoBehaviour
{
    public float speed = 16f;
    private Rigidbody body;
    private PlayerController player;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        if (body == null) body = gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        body.MovePosition(body.position + transform.forward * speed * Time.fixedDeltaTime);
        if (player == null) player = FindAnyObjectByType<PlayerController>();
        if (player != null && transform.position.z < player.transform.position.z - 40f) Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<PlayerController>() != null && GameManager.Instance != null)
        {
            GameManager.Instance.Lose("You crashed into a car!");
        }
    }
}
