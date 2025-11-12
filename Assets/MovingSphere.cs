using UnityEngine;
using UnityEngine.InputSystem;

public class MovingSphere : MonoBehaviour
{
    //This line will likely bug out as in unity c# projects unity is in charge of
    //adding classes to the project files and often does it wrong
    //without the help of a purpose made unity plugin
    //for example here is the custom unity plugin for neovim
    //(https://github.com/walcht/neovim-unity)
    
    //or just manully regening the project files
    // So its just annoying not really show stopping

    //MovingSphere otherMovingSphere;

    Rigidbody sphereRigidbody;

    InputAction moveAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereRigidbody = GetComponent<Rigidbody>();

        moveAction = InputSystem.actions.FindAction("Move");

        // lsp should complain about the tag to string comprison
        // if the unity specfic lsp stuff is working
        // (seen here https://github.com/microsoft/Microsoft.Unity.Analyzers/tree/main)
        // nice to have but not needed
        if (tag == "Player")
        {
            Debug.Log("This script is on a player");
        }

    }

    // Update is called once per frame
    void Update()
    {
        var moveVelocity = moveAction.ReadValue<Vector2>();
        sphereRigidbody.linearVelocity = new Vector3(moveVelocity.x, 0, moveVelocity.y);
    }
}
