using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform view;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] private float factor = 0.3f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void LateUpdate()
    {
        transform.position = startPosition + new Vector3(view.position.x, view.position.y) * factor;
    }
}
