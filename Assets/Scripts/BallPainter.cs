using UnityEngine;

public class BallPainter : MonoBehaviour
{
    public Color paintColor = new Color(0.498f, 1f, 0f);

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<PlatformSegment>() == null) return;

        ContactPoint contact = collision.contacts[0];

        int splatCount = Random.Range(4, 7);
        for (int i = 0; i < splatCount; i++)
        {
            GameObject splat = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(splat.GetComponent<Collider>());

            float size = Random.Range(0.2f, 0.5f);
            Vector2 offset = Random.insideUnitCircle * 0.3f;

            splat.transform.position = contact.point + new Vector3(offset.x, 0.01f, offset.y);
            splat.transform.localScale = new Vector3(size, 0.03f, size * Random.Range(0.6f, 1.0f));
            splat.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);

            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = paintColor;
            splat.GetComponent<MeshRenderer>().material = mat;
            splat.transform.SetParent(collision.gameObject.transform);
        }
    }
}