using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraScriptMedium : MonoBehaviour
{
    public float translationSpeed = 0.05f;
    public float altitude = 7f;

    public float zoomSpeed = 14f;
    

    private Camera _camera;

    private RaycastHit _hit;
    private Ray _ray;

    private Vector3 _forwardDir;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _forwardDir = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        
        // help with limiting camera movement and zoom
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
            _TranslateCamera(0);
        if (Input.GetKey(KeyCode.RightArrow))
            _TranslateCamera(1);
        if (Input.GetKey(KeyCode.DownArrow))
            _TranslateCamera(2);
        if (Input.GetKey(KeyCode.LeftArrow))
            _TranslateCamera(3);

        /*if (Math.Abs(Input.mouseScrollDelta.y) > 0f)
             _Zoom(Input.mouseScrollDelta.y > 0f ? 1 : -1);
        */

        if (_camera.orthographic)
            _camera.orthographicSize -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
           
        else
            _camera.fieldOfView -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
    }

    private void _TranslateCamera(int dir)
    {
        if (dir == 0)       // top
            transform.Translate(_forwardDir * Time.deltaTime * translationSpeed, Space.World);
        else if (dir == 1)  // right
            transform.Translate(transform.right * Time.deltaTime * translationSpeed);
        else if (dir == 2)  // bottom
            transform.Translate(-_forwardDir * Time.deltaTime * translationSpeed, Space.World);
        else if (dir == 3)  // left
            transform.Translate(-transform.right * Time.deltaTime * translationSpeed);

        int layerMask = 1 << 6;
        // translate camera at proper altitude: cast a ray to the ground
        // and move up the hit point
        _ray = new Ray(transform.position, Vector3.up * -1000f);
        if (Physics.Raycast(
                _ray,
                out _hit,
                1000f,
                layerMask
            ))
            transform.position = _hit.point + Vector3.up * altitude;
    }
    
    /*
    private void _Zoom(int zoomDir)
    {
        // apply zoom
        _camera.orthographicSize += zoomDir * Time.deltaTime * zoomSpeed;
        // clamp camera distance
        _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize, 5.5f, 29f);
    }
        */
    }



