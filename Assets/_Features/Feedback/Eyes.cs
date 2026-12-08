using UnityEngine;

public class Eyes : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] pupils;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float reach = 0.05f;

    private Vector3[] startPositions;
    private Vector3 target;

    private void Awake()
    {
        startPositions = new Vector3[pupils.Length];
        for (int i = 0; i < pupils.Length; i++) startPositions[i] = pupils[i].localPosition;
    }

    private void LateUpdate()
    {
        for (int i = 0; i < pupils.Length; i++)
        {
            Vector3 direction = (pupils[i].parent.InverseTransformPoint(target) - startPositions[i]).normalized;
            pupils[i].localPosition = startPositions[i] + direction * reach;
        }
    }

    public void LookAt(Vector3 worldPosition) => target = worldPosition;
}
