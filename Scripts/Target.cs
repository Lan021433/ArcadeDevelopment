using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    private float resetTime = 3f;
    private SpriteRenderer sr;
    private Collider2D col;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float moveSpeed = 5;
    private Transform targetDestination;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        targetDestination = pointA;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, targetDestination.position, moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PointA"))
        {
            ChangeTargetDestination();
        }
        if (collision.CompareTag("PointB"))
        {
            RechangeTargetDestination();
        }
    }

    void ChangeTargetDestination()
    {
        targetDestination = pointB;
    }

    void RechangeTargetDestination()
    {
        targetDestination = pointA;
    }

    public void F_Hit()
    {
        Debug.Log("F_Hit Called!!!");
        col.enabled = false;
        sr.enabled = false;
        StartCoroutine (CR_Reset());
    }

    private IEnumerator CR_Reset()
    {
        yield return new WaitForSeconds(resetTime);
        sr.enabled = true;
        col.enabled = true;
    }

}
