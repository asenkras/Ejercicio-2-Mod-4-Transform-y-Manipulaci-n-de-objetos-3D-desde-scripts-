using UnityEngine;

public class PlanetaRotacion : MonoBehaviour
{
    public float velocidadS = 50f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up * velocidadS * Time.deltaTime);
    }
}
