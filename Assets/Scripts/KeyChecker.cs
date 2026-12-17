using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KeyChecker : MonoBehaviour
{

    public string targetTag = "Goal";
    public Master master;

    private bool _scored;

    private void OnCollisionEnter(Collision collision)
    {
        if (!_scored && collision.gameObject.CompareTag(targetTag))
        {
            _scored = true;
            if (master != null)
            {
                master.AddScore(1);
            }
        }
        
    }
}
