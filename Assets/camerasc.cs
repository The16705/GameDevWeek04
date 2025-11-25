using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camerasc : MonoBehaviour
{
    GameObject hero;
    float speed;
    float panjangray;
    Vector3 original;
    // Start is called before the first frame update
    void Start()
    {
        hero = GameObject.Find("hero");
        original = hero.transform.position;
        this.transform.rotation = hero.transform.rotation;

        Vector3 poscam = hero.transform.localPosition;
        poscam -= this.transform.forward * 5f;
        this.transform.position = poscam; 
    }

    // Update is called once per frame
    void Update()
    {
        mousemove();
        raycast();

    }

    void mousemove(){
            this.transform.RotateAround(hero.transform.position, Vector3.up, Input.GetAxis("Mouse X") * 4f);
        if(this.transform.localEulerAngles.x > 0 && this.transform.localEulerAngles.x < 70){
            this.transform.RotateAround(hero.transform.position, Vector3.left, Input.GetAxis("Mouse Y") * 4f);
        }else if(this.transform.localEulerAngles.x > 340){
            this.transform.RotateAround(hero.transform.position, Vector3.left, -0.1f);
        }else if(this.transform.localEulerAngles.x > 50){
            this.transform.RotateAround(hero.transform.position, Vector3.left, 0.1f);
        }
        transform.LookAt(hero.transform);
    }

    void raycast() {
 float panjangray = 400f;
 RaycastHit hit;
 Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
 Debug.DrawRay(ray.origin, ray.direction * panjangray, Color.red);
 if (Physics.Raycast(ray, out hit, panjangray)){
 if (hit.transform.name == "tembok"){
this.transform.position = Vector3.Lerp(this.transform.position, this.transform.position + this.transform.forward * 5f, Time.deltaTime);
             }else{
                float distance = Vector3.Distance(original, this.transform.position);
                Debug.Log(distance);
                if(distance > 0.01f && distance < 10f){
                    this.transform.position = Vector3.Lerp(this.transform.position, this.transform.position - this.transform.forward * 5f, Time.deltaTime);
                }
             }
                
         }
    }
}
    
