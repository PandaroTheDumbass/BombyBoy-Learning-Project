using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movespeed = 5f;
    Rigidbody2D playerRb;
    private Vector2 moveinput;
    private void Awake()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveinput = Vector2.zero;
        var keyboard = Keyboard.current;

        if (keyboard.wKey.isPressed) moveinput.y += 1f;
        if (keyboard.aKey.isPressed) moveinput.x -= 1f;
        if (keyboard.sKey.isPressed) moveinput.y -= 1f;
        if (keyboard.dKey.isPressed) moveinput.x += 1f;

        moveinput = moveinput.normalized;
    }
    private void FixedUpdate()
    {
        playerRb.linearVelocity = movespeed * moveinput;
    }
}
