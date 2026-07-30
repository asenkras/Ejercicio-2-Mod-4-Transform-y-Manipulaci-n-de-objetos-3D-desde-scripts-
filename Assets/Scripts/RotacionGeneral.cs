using UnityEngine;

public class Rotacion : MonoBehaviour
{
    public Transform Sol;
    public Transform Planeta;
    public float velocidad = 50f;
    public float anguloRotacion = 20f;    
   
   
    

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Sol.transform.Rotate(Vector3.up * velocidad * Time.deltaTime);

       Planeta.transform.RotateAround(Sol.position, Vector3.up, anguloRotacion * Time.deltaTime);
       
    }
}
