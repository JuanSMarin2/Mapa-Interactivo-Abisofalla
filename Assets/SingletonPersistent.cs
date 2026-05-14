using UnityEngine;

public class SingletonPersistent : MonoBehaviour
{
   

        private static SingletonPersistent instance;
    
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
    
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
}
