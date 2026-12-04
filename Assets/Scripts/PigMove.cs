using UnityEngine;

// Clase que permite mover un obxecto (porco) cara a outro obxecto (goal) na escena 3D.
// O porco orientase e desprazase cara ao obxecto goal mentres a distancia sexa maior que 2 unidades.
// Inclúe parámetros para controlar a velocidade de desprazamento.

public class PigMove : MonoBehaviour {

    // goal: obxecto destino ao que se move o porco.
    // direction: vector de dirección cara ao destino.
    // speed: velocidade de desprazamento.

    // Límites del plano
    public float minX = -10f;
    public float maxX = 10f;
    public float minZ = -10f;
    public float maxZ = 10f;
    public GameObject goal;
    Vector3 direction;
    public float speed = 5f;

    private float altura;

    private void Start() {
        altura = transform.position.y;
    }

    // LateUpdate chámase despois de Update en cada fotograma.
    // Calcula a dirección cara ao obxecto goal e orienta o porco cara a el.
    // Se a distancia ao destino é maior que 2:
    //   - Desprázase cara ao destino segundo a velocidade indicada.
    private void LateUpdate() {

        direction = this.transform.position - goal.transform.position;
        this.transform.LookAt(goal.transform.position);

        // Evitar que el cerdo se incline hacia arriba o abajo
        direction.y = 0;

        if(direction.magnitude > 2){
            Vector3 velocity = direction.normalized * speed * Time.deltaTime;
            this.transform.position = this.transform.position + velocity;
        }

        // Evitar que el cerdo salga del plano
        Vector3 position = this.transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.z = Mathf.Clamp(position.z, minZ, maxZ);

        this.transform.position = position;
    }
}
