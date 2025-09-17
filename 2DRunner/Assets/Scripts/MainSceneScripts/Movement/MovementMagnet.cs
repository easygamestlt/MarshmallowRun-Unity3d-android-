using UnityEngine;

public class MovementMagnet : MonoBehaviour
{
    private AbilityScript abilityScript;
    private GameObject playerTr;
    private void Start()
    {
        playerTr = GameObject.FindGameObjectWithTag("Player");
        abilityScript = FindObjectOfType<AbilityScript>();
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "magnetTrigger" && abilityScript.isMagnet)
        {
            transform.position = Vector3.LerpUnclamped(transform.position, playerTr.transform.position, 0.1f);
        }
    }

}
