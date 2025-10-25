using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    public Transform playerBody;
    public Vector3 offset = new Vector3(0, 0.8f, 0);

    void LateUpdate()
    {
        transform.position = playerBody.position + offset;   // Suivre la position du joueur
        transform.rotation = playerBody.rotation;            // Copier la rotation du joueur
    }
}
