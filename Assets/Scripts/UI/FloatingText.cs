using UnityEngine;
using TMPro; // Sử dụng TextMeshPro cho chữ sắc nét

public class FloatingText : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 2f;
    public float destroyTime = 1f;
    public Vector3 randomizeOffset = new Vector3(0.5f, 0.5f, 0);

    private TextMeshPro textMesh;
    private Color textColor;

    private void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        if (textMesh != null)
        {
            textColor = textMesh.color;
        }

        // Tạo vị trí nảy số ngẫu nhiên một chút để các số không đè lên nhau
        transform.localPosition += new Vector3(
            Random.Range(-randomizeOffset.x, randomizeOffset.x),
            Random.Range(-randomizeOffset.y, randomizeOffset.y),
            0);

        // Hủy object sau destroyTime (1 giây)
        Destroy(gameObject, destroyTime);
    }

    private void Update()
    {
        // Bay từ từ lên trên
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // Code làm mờ chữ dần dần (Fade Out)
        if (textMesh != null)
        {
            textColor.a -= (1f / destroyTime) * Time.deltaTime;
            textMesh.color = textColor;
        }
    }
}