# Descrición

Nueva escena llamada ***NewScene*** reutilizando el escenario y los elementos de la escena del aldeano y los cerdos.

## Implementaciones

- Los cerdos en lugar de acercarse al aldeano, ahora se alejan con una pequeña modificación.

```csharp
    direction = this.transform.position - goal.transform.position;
```
- Para que los cerdos no saliesen del plano y del eje Y, he añadido unas variables para mantenerlos dentro de unos límites.

```csharp
    // Límites del plano
    public float minX = -10f;
    public float maxX = 10f;
    public float minZ = -10f;
    public float maxZ = 10f;
    private float altura;
```

```csharp
    private void Start() {
        altura = transform.position.y;
    }

    // Evitar que el cerdo se incline hacia arriba o abajo
        direction.y = 0;

    position.x = Mathf.Clamp(position.x, minX, maxX);
    position.z = Mathf.Clamp(position.z, minZ, maxZ);
```