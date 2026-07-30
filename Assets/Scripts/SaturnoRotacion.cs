using UnityEngine;

public class SaturnoRotacion : MonoBehaviour
{
    public float velocidad = 50f;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up * velocidad * Time.deltaTime);
    }
}
