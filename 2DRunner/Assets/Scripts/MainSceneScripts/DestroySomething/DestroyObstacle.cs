using UnityEngine;

/*
        Уничтожения объекта препятствия который вышел за границы экрана  
 */
public class DestroyObstacle : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag == "destroyer")//уничтожать если препяствие вышло из триггера уничтожителя
        {
            Destroy(gameObject);
        }
    }
}
