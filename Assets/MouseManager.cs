/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Needed to potentially restart/end the game */

//public class MouseManager : MonoBehaviour
/*{
    public GameObject thePrefabToSpawn;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Camera theCamera = Camera.main;
            Ray ray = theCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo))
            {
                Debug.Log("Yes, we hit " + hitInfo.collider.gameObject.name);
                // Vector3 spawnSpot = hitInfo.point;
                Vector3 spawnSpot = hitInfo.collider.transform.position + hitInfo.normal;
                Instantiate(thePrefabToSpawn, spawnSpot, Quaternion.identity);
            }
        }
    }
} */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Needed to potentially restart/end the game

public class MouseManager : MonoBehaviour
{
    // Public references for the different objects to spawn
    public GameObject SpherePrefab;
    public GameObject CapsulePrefab;
    public GameObject CylinderPrefab;

    // Timer variables
    private float gameTimer = 60f; // 1 minute (60 seconds)
    private bool isGameOver = false;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Game started! You have 1 minute to play.");
    }

    // Update is called once per frame
    void Update()
    {/*
        // --- 4. Timer Logic ---
        if (!isGameOver)
        {
            gameTimer -= Time.deltaTime;

            // Simple visual feedback (You'd typically use UI text for this)
            if (Mathf.FloorToInt(gameTimer) % 10 == 0 && gameTimer > 0 && gameTimer < 59.5f)
            {
                Debug.Log($"Time remaining: {Mathf.FloorToInt(gameTimer)} seconds");
            }

            if (gameTimer <= 0)
            {
                gameTimer = 0;
                isGameOver = true;
                Debug.Log("TIME IS UP! GAME OVER.");
                // You can add logic here like: SceneManager.LoadScene("GameOverScene");
            }
        }*/

        // --- 1, 2, 3. Input and Spawning Logic ---
        // Check for any mouse button press and if the game isn't over
        if (!isGameOver && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
        {
            HandleClick();
        }
    }

    private void HandleClick()
    {
        Camera theCamera = Camera.main;
        Ray ray = theCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;

        // Ensure we hit *something*
        if (Physics.Raycast(ray, out hitInfo))
        {
            // Optional: Check if the hit object is the specific cube (e.g., using a Tag)
            if (hitInfo.collider.gameObject.name != "Cube")
            {
                // return; // Uncomment this if you only want clicks on the cube to do anything
            }

            // Get the normal vector of the face that was hit
            Vector3 normal = hitInfo.normal;

            // Calculate the spawn position one unit out from the cube's center on the hit face
            Vector3 spawnSpot = hitInfo.collider.transform.position + normal;

            // Determine which face was hit based on the normal (e.g., +/- 1.0 on a primary axis)

            GameObject objectToSpawn = null;

            // Check for Left/Right sides (Normal is Vector3.right or Vector3.left)
            // Normal: (1, 0, 0) or (-1, 0, 0) - This is the X-axis
            if (Mathf.Abs(normal.x) > 0.9f) // A near-perfect X-axis normal
            {
                // 1. Left Side Click (Normal.x is negative, e.g., -1) using Left Mouse Button (0)
                if (normal.x < 0 && Input.GetMouseButtonDown(0))
                {
                    objectToSpawn = SpherePrefab;
                    Debug.Log("Left Side (LMB): Spawned Sphere");
                }
                // 2. Right Side Click (Normal.x is positive, e.g., 1) using Right Mouse Button (1)
                else if (normal.x > 0 && Input.GetMouseButtonDown(1))
                {
                    objectToSpawn = CapsulePrefab;
                    Debug.Log("Right Side (RMB): Spawned Capsule");
                }
            }

            if (Mathf.Abs(normal.z) > 0.9f) // A near-perfect X-axis normal
            {
                // 1. Left Side Click (Normal.x is negative, e.g., -1) using Left Mouse Button (0)
                if (normal.z < 0 && Input.GetMouseButtonDown(0))
                {
                    objectToSpawn = CapsulePrefab;
                    // Debug.Log("Left Side (LMB): Spawned Sphere");
                }
                // 2. Right Side Click (Normal.x is positive, e.g., 1) using Right Mouse Button (1)
                else if (normal.z > 0 && Input.GetMouseButtonDown(1))
                {
                    objectToSpawn = CapsulePrefab;
                    Debug.Log("Right Side (RMB): Spawned Capsule");
                }
            }

            // Check for Upper/Bottom sides (Normal is Vector3.up or Vector3.down)
            // Normal: (0, 1, 0) or (0, -1, 0) - This is the Y-axis
            else if (Mathf.Abs(normal.y) > 0.9f) // A near-perfect Y-axis normal
            {
                // 3. Upper or Bottom Side Click (Y-axis) using Left Mouse Button (0)
                // We don't check normal.y < 0 or > 0, just that it's the Y-axis face
                if (Input.GetMouseButtonDown(0))
                {
                    objectToSpawn = CylinderPrefab;
                    Debug.Log("Upper/Bottom Side (LMB): Spawned Cylinder");
                }
            }
            // Note: Clicks on the Front/Back (Z-axis) faces are now ignored if they don't meet other criteria.

            // If a valid object was found, instantiate it
            if (objectToSpawn != null)
            {
                if (objectToSpawn == CylinderPrefab)
                {
                    Instantiate(objectToSpawn, spawnSpot + new Vector3(0, .5f, 0), Quaternion.identity);
                }
                else
                {
                    Instantiate(objectToSpawn, spawnSpot, Quaternion.identity);
                }
            }
        }
    }
}
