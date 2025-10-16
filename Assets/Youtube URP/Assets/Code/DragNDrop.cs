using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragNDrop : MonoBehaviour
{
    private const string Tag = "Draggable";
    [SerializeField] private  KeyCode _dropWithForceKey = KeyCode.Mouse1;
    [SerializeField] private int _dropForce = 1000;
    [SerializeField] private int _speedOfDrag = 5;
    [SerializeField] private KeyCode _dragKey = KeyCode.Mouse0;
    [SerializeField] private int MaxRayDistance = 3;
    [SerializeField] private Transform _playerCamera;
    [SerializeField] private Transform _pickUpSocket;

    [SerializeField] private LayerMask _defaultLayerMask;
    private GameObject _draggableObject;
    private Rigidbody _rbOfDraggableObject;

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;

        if (Physics.Raycast(_playerCamera.position, _playerCamera.forward, out hit, MaxRayDistance, _defaultLayerMask))
        {
            if (hit.transform.CompareTag(Tag))
            {
                Debug.Log("Seee Draggable");

                if (Input.GetKey(_dragKey))
                {
                    PrepareForDrag(hit);
                }
            }
        }

        if (_draggableObject != null)
        {
            CheckDropButton();
            CheckDropWithForceButton();
        }
    }

    private void CheckDropWithForceButton()
    {
        if (Input.GetKeyUp(_dropWithForceKey))
        {
            DropWithForce();
        }
    }

    private void CheckDropButton()
    {
        if (Input.GetKeyUp(_dragKey))
        {
            Drop();
        }
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(_dragKey) && _draggableObject != null)
            Drag();
    }

    private void Drag()
    {
        Vector3 dragDirection = _pickUpSocket.position - _draggableObject.transform.position;
        _rbOfDraggableObject.linearVelocity = dragDirection * _speedOfDrag;
    }

    private void Drop()
    {
        _draggableObject.GetComponent<Draggable>().PrepareForDrop();
        _draggableObject = null;
        _rbOfDraggableObject = null;
    }

    private void DropWithForce()
    {
        _draggableObject.GetComponent<Draggable>().DropWithForce(_playerCamera.forward, _dropForce);

        _draggableObject = null;
        _rbOfDraggableObject = null;
    }

    private void PrepareForDrag(RaycastHit hit)
    {
        _draggableObject = hit.transform.gameObject;
        _rbOfDraggableObject = _draggableObject.GetComponent<Rigidbody>();
        _draggableObject.GetComponent<Draggable>().PrepareForDrag();
    }
}
