using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Variables")]
    [SerializeField] InputAction action;
    [SerializeField] InputAction rotation;
    [SerializeField] float actionStrengh = 10f;
    [SerializeField] float rotationStrengh = 100f;
    [SerializeField] AudioClip mainEngineClip;
    [SerializeField] ParticleSystem actionSystem;
    [SerializeField] ParticleSystem rightRotationSystem;
    [SerializeField] ParticleSystem leftRotationSystem;

    [Header("Attributes")]
    Rigidbody rb;
    AudioSource audioSource;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        action.Enable();
        rotation.Enable();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    private void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            RotateRight();
        }
        else if (rotationInput > 0)
        {
            RotateLeft();
        }
        else
        {
            StopRotating();
        }
    }

    private void RotateRight()
    {
        ApplyRotation(rotationStrengh);
        if (!rightRotationSystem.isPlaying)
        {
            leftRotationSystem.Stop();
            rightRotationSystem.Play();
        }
    }

    private void RotateLeft()
    {
        ApplyRotation(-rotationStrengh);
        if (!leftRotationSystem.isPlaying)
        {
            rightRotationSystem.Stop();
            leftRotationSystem.Play();
        }
    }

    private void StopRotating()
    {
        rightRotationSystem.Stop();
        leftRotationSystem.Stop();
    }

    private void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);
        rb.freezeRotation = false;
    }

    private void ProcessThrust()
    {
        if (action.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }

    private void StartThrusting()
    {
        rb.AddRelativeForce(Vector3.up * actionStrengh * Time.fixedDeltaTime);
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngineClip);
        }
        if (!actionSystem.isPlaying)
        {
            actionSystem.Play();
        }
    }

    private void StopThrusting()
    {
        audioSource.Stop();
        actionSystem.Stop();
    }

}
