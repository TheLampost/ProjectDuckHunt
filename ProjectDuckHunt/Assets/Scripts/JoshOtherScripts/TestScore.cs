using UnityEngine;
using UnityEngine.InputSystem;

public class TestScore : MonoBehaviour
{
    [SerializeField] private int pointsToAdd = 100; 
    private void Update() 
    { 
        if (Keyboard.current.vKey.wasPressedThisFrame) 
        { 
            ScoreManager.Instance.AddScore(pointsToAdd); 
        } 
    }

}
