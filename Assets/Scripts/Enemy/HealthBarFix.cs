using UnityEngine;

public class HealthBarFix : MonoBehaviour
{
    private Transform target;
    private Vector3 offset;

    void Start()
    {
        target = transform.parent;

        offset = transform.position - target.position;

        transform.SetParent(null);

        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    void LateUpdate()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }
        transform.position = target.position + offset;
        transform.rotation = Quaternion.identity;
    }
}