using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cubemove : MonoBehaviour
{
float speed = 5f;
Vector3 pusat;
Transform obj;

void Start()
{
 obj = GameObject.Find("pusat").transform;
 pusat = new Vector3(obj.position.x, obj.position.y, obj.position.z + 5f);
}
void Update()
{
 pusat = Quaternion.AngleAxis(speed, Vector3.up) * pusat;
 this.transform.position = obj.position + pusat;
}
}
