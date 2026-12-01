using System;
using UnityEngine;

public class Openable : Interactable
{
    [SerializeField]
    private Vector3 _openOffset;

    [SerializeField]
    private Vector3 _openAngles;

    [SerializeField]
    private float _duration = 0.5f;

    private Vector3 _closedPosition;
    private Quaternion _closedRotation;
    private Quaternion _openRotation;

    private bool _isOpen;
    private float _progress;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
            _closedPosition = transform.localPosition;
            _closedRotation = transform.localRotation;
            _openRotation = _closedRotation * Quaternion.Euler(_openAngles);
    }

    // Update is called once per frame
    void Update()
    {
        float target = _isOpen ? 1f : 0f;

        if(_progress == target)
        {
            return;
        }

        _progress = Mathf.MoveTowards(
            _progress, target, Time.deltaTime / MathF.Max(_duration, 0.01f));

        transform.localPosition = _closedPosition + _openOffset * _progress;

        transform.localRotation = Quaternion.Slerp(
            _closedRotation, _openRotation, _progress);
    }

    public override void Interact()
    {
        _isOpen = !_isOpen;
        Debug.Log($"Toggled {name}, open = {_isOpen}");
    }
}
