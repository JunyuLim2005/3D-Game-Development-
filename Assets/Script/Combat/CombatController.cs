using UnityEngine;
using UnityEngine.EventSystems;

public class CombatController : MonoBehaviour
{
    MeeleFighter meeleFighter;

    private void Awake()
    {
        meeleFighter = GetComponent<MeeleFighter>();
    }

    private void Update()
    {
        if (Input.GetButtonDown("Attack1"))
        {
            if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            meeleFighter.TryToAttack(2);
        }
    }
}
