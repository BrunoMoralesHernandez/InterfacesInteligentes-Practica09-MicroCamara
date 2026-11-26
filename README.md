# Práctica 9: Micrófono y cámara — Interfaces Inteligentes

* **Autores:**
  * Bruno Morales Hernández     — alu0101664309@ull.edu.es
  * Francisco Gabriel Ruiz Ruiz — alu0101618586@ull.edu.es
  * Adriel Reyes Suárez         — alu0101640136@ull.edu.es
* **Asignatura:** Interfaces Inteligentes
* **Curso:** 4.º Curso — Ingeniería Informática, ULL — 2026/2027

---

## Descripción

Esta práctica consiste en una escena 3D de Unity en la que conviven dos personajes: **Manolo**, un monstruo que deambula sin rumbo fijo, y un **Footman blanco** que lo persigue sin descanso. Manolo camina en direcciones aleatorias que cambian cada pocos segundos y lleva instalada sobre la espalda una **televisión** y **dos altavoces** montados sobre una estructura metálica. La cámara del juego sigue al Footman desde atrás, de forma que el jugador ve siempre la persecución en tercera persona.

Sobre esa escena se implementan los cuatro bloques de la práctica:

* **Cámara en el televisor:** la imagen capturada por la webcam se muestra en tiempo real en la pantalla del televisor que Manolo lleva a la espalda. El usuario puede encenderla, apagarla y tomar una captura de la imagen actual.
* **Micrófono en bucle:** el audio captado por el micrófono se graba y se reproduce en bucle a través del altavoz asociado a Manolo.
* **Captura de imagen:** la aplicación guarda una fotografía de la webcam en disco como archivo PNG, con un contador incremental.
* **Sonido de colisión:** cuando el Footman blanco alcanza a Manolo, se reproduce un clip de audio desde el `AudioSource` de Manolo.

La escena no utiliza realidad aumentada ni NavMesh: el movimiento de ambos personajes se resuelve con `Rigidbody` cinemáticos y llamadas a `MovePosition`, y la persecución se calcula directamente a partir de la posición del objetivo.

---

## Estructura del repositorio

El repositorio contiene el proyecto de Unity, ignorando las carpetas autogeneradas (`Library/`, `Temp/`, `Logs/`, `.utmp/`, etc.):

```text
.
├── Assets/
│   ├── Scenes/
│   │   └── SampleScene.unity        # Escena única de la práctica
│   ├── Scripts/
│   │   ├── HeroChase.cs             # Persecución del Footman hacia Manolo
│   │   ├── RandomMovement.cs        # Movimiento aleatorio de Manolo
│   │   ├── Recorder.cs              # Grabación y reproducción en bucle del micrófono
│   │   ├── TV.cs                    # WebCamTexture, encendido/apagado y captura PNG
│   │   └── CollisionSound.cs        # Sonido al colisionar con el Footman
│   ├── Audio/                       # Clips de audio (BAIFO CHIQUOTP.ogg, efectos...)
│   ├── Models/Speakers/             # Modelo y prefab de los altavoces
│   ├── tvimMPORT/                   # Modelo del televisor y su material
│   ├── Cyber Monsters 2/            # Modelo, animaciones y prefab de Manolo
│   ├── Mini Legion Footman PBR HP Polyart/  # Modelo y animaciones del Footman
│   ├── Garshasp/One_Eye_Monster/    # Modelo decorativo One_Eye
│   ├── Textures/                    # Materiales del Footman blanco y otros recursos
│   ├── TerrainDemoScene_URP/        # Terreno, vegetación y materiales de la escena
│   └── Settings/                    # Assets de URP
├── media/
│   ├── ManoloDeEspaldas.png         # Vista trasera de Manolo con TV y altavoces
│   ├── ManoloDeFrente.png           # Vista frontal de Manolo
│   └── CapturaRealizadaUnity.png    # Captura de ejemplo tomada por la aplicación
├── Packages/                        # Manifiesto de paquetes de Unity
├── ProjectSettings/                 # Configuración del motor y ejes de entrada
└── README.md
```

> La carpeta `Assets/Capturas/` se crea en tiempo de ejecución: el script `TV.cs` la genera automáticamente y es donde se guardan las capturas tomadas con la tecla correspondiente.

---

## Conceptos clave

Para entender el montaje conviene repasar las APIs y componentes de Unity que se utilizan:

* **`WebCamTexture`:** textura que Unity rellena con los fotogramas de una cámara física. Se obtiene la lista de dispositivos con `WebCamTexture.devices`, se crea la textura con el nombre del dispositivo y se reproduce con `Play()`. La textura se asigna a `material.mainTexture` del televisor para que la imagen aparezca sobre su pantalla.
* **`Microphone`:** API de Unity para acceder al micrófono. `Microphone.Start(dispositivo, loop, duración, frecuencia)` comienza a grabar en un búfer circular; `Microphone.GetPosition` indica cuánto se ha grabado; `Microphone.End` detiene la captura.
* **`AudioSource`:** componente que reproduce un `AudioClip`. En esta práctica se usa para reproducir el audio del micrófono en bucle y para el sonido de colisión.
* **`Input.GetButtonDown`:** consulta los ejes definidos en el **Input Manager** clásico. El proyecto usa los ejes `Record`, `RecordStop`, `TVStart`, `TVStop` y `TVSnapshot`, asociados a las teclas R, T, S, P y X.
* **`Rigidbody` cinemático:** los dos personajes se mueven con `MovePosition` y `MoveRotation`, sin verse afectados por la gravedad ni por fuerzas externas. Esto permite controlar su posición y orientación de forma determinista.
* **Jerarquía de cámara:** la `Main Camera` es hija del Footman, por lo que hereda automáticamente su posición y rotación. No hace falta un script de seguimiento: la cámara se mantiene detrás del personaje mientras este persigue a Manolo.

---

## 1. Preparación del proyecto

### 1.1 Entorno y paquetes

El proyecto se ha creado con **Unity 6000.5.11f1** a partir de la plantilla **URP** (*Universal Render Pipeline*). Los paquetes principales que intervienen son:

| Paquete | Versión | Función |
|---|---|---|
| Universal RP | 17.5.0 | Pipeline de renderizado de la escena y de los materiales. |
| Input System | 1.20.0 | Paquete de entrada instalado; el proyecto está configurado en modo **Both**, por lo que siguen funcionando los ejes clásicos del Input Manager. |
| uGUI | 2.5.0 | Interfaz de usuario y recursos de UI. |
| AI Navigation | 2.0.14 | Instalado en el proyecto, aunque la persecución se implementa manualmente y no se usa NavMesh. |

También se importaron los modelos y animaciones de los assets de la escena:

* **Cyber Monsters 2** para Manolo, con su controlador de animación `OnlyIdleCabezon` (estado `Walking`).
* **Mini Legion Footman PBR HP Polyart** para el Footman, con el controlador de animación `OnlyIdleFooooooooooman` (estado `Run`) y el material `PBR-White`.
* **Speakers** para los dos altavoces.
* **tvimMPORT** para el televisor.
* **One_Eye_Monster** para las dos figuras decorativas que acompañan al televisor.

### 1.2 Entrada y configuración

En **Project Settings > Player > Active Input Handling** se dejó el valor **Both**. De esta manera conviven el paquete Input System y el Input Manager clásico que utilizan los scripts mediante `Input.GetButtonDown`.

Los ejes utilizados están definidos en **Project Settings > Input Manager**:

| Eje | Tecla | Acción |
|---|---|---|
| `Record` | R | Iniciar/reanudar la reproducción del micrófono. |
| `RecordStop` | T | Detener la grabación y la reproducción. |
| `TVStart` | S | Encender la webcam y mostrarla en el televisor. |
| `TVStop` | P | Apagar la webcam. |
| `TVSnapshot` | X | Guardar una captura PNG de la imagen actual. |

En **Build Settings** se dejó `Assets/Scenes/SampleScene.unity` como única escena activa.

---

## 2. Montaje de la escena

La escena `SampleScene` contiene un terreno con vegetación, una luz direccional, un volumen global de postprocesado y los dos personajes principales. Manolo parte en la zona central y el Footman aparece desplazado a un lado, por lo que la persecución comienza en cuanto se pulsa **Play**.

### 2.1 Manolo: modelo, movimiento y aspecto

Manolo es una instancia del prefab **Cyber Monsters 2**, escalada a `3` y situada inicialmente en `(2.97, 0, -2.42)`. Sobre el prefab se añadieron los siguientes componentes:

| Componente | Configuración | Función |
|---|---|---|
| `Animator` | Controlador `OnlyIdleCabezon`, estado `Walking` | Animación de caminar. |
| `Rigidbody` | `isKinematic = true` | Movimiento controlado por script. |
| `CapsuleCollider` | `isTrigger = true`, radio `0.37`, altura `2` | Detectar la llegada del Footman. |
| `RandomMovement` | `speed = 4`, `rotationSpeed = 10`, `changeDirectionTime = 2` | Deambular en direcciones aleatorias. |
| `CollisionSound` + `AudioSource` | Clip `BAIFO CHIQUOTP.ogg`, volumen `0.2` | Reproducir el sonido de la colisión. |

El script `RandomMovement` elige una dirección aleatoria en el plano XZ cada **2 segundos**, normaliza el vector para que la velocidad sea constante y aplica el desplazamiento con `Rigidbody.MovePosition`. La rotación se interpola suavemente con `Quaternion.Slerp` para que Manolo gire hacia la dirección de avance sin cambios bruscos.

```csharp
void Update()
{
    timer += Time.deltaTime;
    if (timer >= changeDirectionTime)
    {
        ChooseNewDirection();
        timer = 0f;
    }

    movement = randomDirection * (speed * Time.fixedDeltaTime);
}

void ChooseNewDirection()
{
    float randomX = Random.Range(-1f, 1f);
    float randomZ = Random.Range(-1f, 1f);
    randomDirection = new Vector3(randomX, 0f, randomZ).normalized;
}
```

Como no hay NavMesh ni límites de navegación, Manolo puede caminar en cualquier dirección del terreno. El cambio de rumbo cada dos segundos hace que su trayectoria sea impredecible y que el Footman tenga que corregir constantemente su persecución.

#### Estructura que lleva a la espalda

Sobre la espalda de Manolo se construyó una estructura con primitivas de Unity:

* Un **mástil vertical** (`Cylinder`) unido al hueso/transform del personaje.
* Un **travesaño horizontal** (`Cylinder (1)`) en la parte superior.
* Dos **brazos diagonales** (`Cylinder (2)` y `Cylinder (3)`) que sostienen los altavoces.
* El **televisor** (`tv`, importado de `tvimMPORT`), centrado sobre la espalda y con la pantalla orientada hacia atrás, de modo que se ve desde detrás de Manolo.
* Una **pantalla** (`Pantalla`), cubo con material propio, colocada sobre la cara visible del televisor. Es el objeto que recibe la textura de la webcam.
* Dos **altavoces** (`SpeakersRecorder` y `SpeakersCollision`) en los extremos de los brazos.
* Dos **figuras decorativas One_Eye** sobre el travesaño, a ambos lados del televisor.

Todos estos objetos son hijos del transform de Manolo, por lo que se mueven y giran con él. La estructura se ve claramente en las siguientes imágenes:

| Vista trasera | Vista frontal |
|---|---|
| ![Manolo de espaldas](media/ManoloDeEspaldas.png) | ![Manolo de frente](media/ManoloDeFrente.png) |
| *Se aprecian el mástil, la pantalla del televisor (orientada hacia atrás) y los dos altavoces.* | *Se aprecian la parte posterior del televisor, los altavoces y las dos figuras One_Eye.* |

### 2.2 FootmanBlanco y cámara de persecución

El **FootmanBlanco** es una instancia de `FootmanPBR.prefab` con el material `PBR-White`. Se le añadieron:

| Componente | Configuración | Función |
|---|---|---|
| Etiqueta | `Hero` | Identificar al perseguidor en las colisiones. |
| `Rigidbody` | `isKinematic = true` | Movimiento controlado por script. |
| `CapsuleCollider` | No trigger, radio `0.5`, altura `2` | Colisionar con el `CapsuleCollider` trigger de Manolo. |
| `HeroChase` | `speed = 3`, `target = Manolo` | Perseguir a Manolo sin descanso. |
| `Animator` | Controlador `OnlyIdleFooooooooooman`, estado `Run` | Animación de carrera. |

El script `HeroChase` calcula en cada fotograma el vector que une al Footman con Manolo, elimina la componente vertical para que no se eleve, normaliza la dirección y mueve el `Rigidbody` con `MovePosition`. La orientación se actualiza con `Quaternion.LookRotation` y `Slerp`, de modo que el soldado siempre mira hacia su objetivo mientras corre.

```csharp
void Update()
{
    Vector3 direction = (target.position - transform.position).normalized;
    movement = new Vector3(direction.x, 0f, direction.z) * (speed * Time.fixedDeltaTime);

    lookDirection = target.transform.position - transform.position;
    lookDirection.y = 0f;
}

void FixedUpdate()
{
    myRigidbody.MovePosition(transform.position + movement);

    Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
    myRigidbody.MoveRotation(
        Quaternion.Slerp(myRigidbody.rotation, targetRotation, 10f * Time.fixedDeltaTime)
    );
}
```

La **Main Camera** está añadida como hija del Footman, en la posición local `(-0.18, 4.73, -7.28)` y con una ligera inclinación hacia abajo. De este modo la cámara queda detrás y por encima del soldado, mostrando tanto al perseguidor en primer plano como a Manolo al fondo. Al ser hija del Footman, la cámara sigue automáticamente todos sus desplazamientos y giros.

### 2.3 Jerarquía resumida

```text
SampleScene
├── Directional Light
├── Global Volume
├── Terrain
├── Manolo
│   ├── Cylinder (mástil)
│   ├── Cylinder (1) (travesaño)
│   ├── Cylinder (2) (brazo izquierdo)
│   ├── Cylinder (3) (brazo derecho)
│   ├── SpeakersRecorder
│   ├── SpeakersCollision
│   ├── tv
│   │   └── Pantalla
│   ├── One_Eye
│   └── One_Eye (1)
└── FootmanBlanco
    └── Main Camera
```

---

## 3. Cámara: televisor y captura de imágenes

### 3.1 `TV.cs`: la webcam sobre el televisor

El script `TV.cs` está colocado en el objeto **Pantalla**, que es el cubo con material propio que hace de superficie del televisor. En `Start()` se obtiene el `Renderer`, se guarda una instancia del material (`renderer.material`) y se crea la `WebCamTexture` usando el primer dispositivo disponible:

```csharp
Renderer renderer = GetComponent<Renderer>();
tvMaterial = renderer.material;

savePath = Application.dataPath + "/Capturas/";
if (!Directory.Exists(savePath))
    Directory.CreateDirectory(savePath);

WebCamDevice[] devices = WebCamTexture.devices;
if (devices.Length > 0)
    webcamTexture = new WebCamTexture(devices[0].name);
```

La textura no se reproduce automáticamente. Es necesario pulsar **S** para encenderla:

```csharp
if (Input.GetButtonDown("TVStart"))
{
    tvMaterial.mainTexture = webcamTexture;
    webcamTexture.Play();
}

if (Input.GetButtonDown("TVStop"))
{
    webcamTexture.Stop();
}
```

Así, el televisor permanece apagado hasta que el usuario lo enciende y deja de mostrar imagen cuando lo apaga. Al asignar la textura al material de la pantalla, la imagen de la cámara se ve **en tiempo real** sobre el televisor que Manolo lleva a la espalda. Además, como se usa `renderer.material` y no `sharedMaterial`, Unity crea una instancia del material para este objeto y no se modifica el material original del asset.

### 3.2 Captura de imagen

La captura se realiza con la tecla **X**. El script comprueba que la webcam esté reproduciéndose, crea una `Texture2D` del mismo tamaño que la imagen actual, copia los píxeles con `GetPixels()` y los aplica con `Apply()`. Después codifica la textura como PNG y la escribe en disco:

```csharp
if (Input.GetButtonDown("TVSnapshot"))
{
    if (webcamTexture.isPlaying)
    {
        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();

        File.WriteAllBytes(
            savePath + captureCounter.ToString() + ".png",
            snapshot.EncodeToPNG()
        );

        captureCounter++;
    }
}
```

Las capturas se guardan en `Application.dataPath + "/Capturas/"`. En el editor de Unity eso equivale a `Assets/Capturas/`; en una build de escritorio, a la carpeta `_Data` de la aplicación. El nombre del archivo es incremental: `1.png`, `2.png`, etc.

### 3.3 Captura de ejemplo realizada con la aplicación

La siguiente imagen se tomó pulsando **X** con la aplicación en ejecución. Es la captura guardada por `TV.cs` y muestra la imagen que estaba viendo la webcam en ese momento:

![Captura tomada con la aplicación](media/CapturaRealizadaUnity.png)

*Captura obtenida desde la propia aplicación con la tecla `TVSnapshot` (X). La imagen se guardó como PNG en la carpeta `Capturas/` y conserva la resolución de la `WebCamTexture` (640 × 480 en esta prueba).*

---

## 4. Micrófono: grabación y reproducción en bucle

### 4.1 `Recorder.cs`

El script `Recorder.cs` está asociado al altavoz **SpeakersRecorder** y utiliza su `AudioSource`. En `Start()` selecciona el primer micrófono disponible, activa el bucle del `AudioSource` y comienza a grabar:

```csharp
if (Microphone.devices.Length > 0)
{
    microphoneDevice = Microphone.devices[0];
    audioSource.loop = true;
    IniciarGrabacion();
}

private void IniciarGrabacion()
{
    audioSource.clip = Microphone.Start(microphoneDevice, true, 10, 44100);
}
```

`Microphone.Start` se llama con `loop = true`, por lo que el micrófono graba continuamente en un búfer circular de 10 segundos a 44 100 Hz. El `AudioSource` también tiene `loop = true`, de modo que, cuando se reproduce, el audio se repite indefinidamente.

La reproducción no empieza sola: hay que pulsar **R**. En ese momento el script comprueba si el micrófono se había detenido y, si es necesario, lo vuelve a iniciar. Después lanza una corrutina que espera a que haya datos disponibles antes de llamar a `Play()`:

```csharp
if (Input.GetButtonDown("Record"))
{
    if (!Microphone.IsRecording(microphoneDevice))
        IniciarGrabacion();

    if (!audioSource.isPlaying)
        StartCoroutine(EsperarYReproducir());
}

private IEnumerator EsperarYReproducir()
{
    while (Microphone.GetPosition(microphoneDevice) <= 0)
    {
        if (!Microphone.IsRecording(microphoneDevice))
            yield break;
        yield return null;
    }

    audioSource.Play();
}
```

La espera es importante porque `Microphone.Start` no rellena el clip de forma instantánea: si se llamara a `Play()` en el mismo fotograma, podría reproducirse un clip vacío o producirse un error. La corrutina espera sin bloquear Unity hasta que `Microphone.GetPosition` devuelve un valor mayor que cero.

La tecla **T** detiene la reproducción y finaliza la captura del micrófono:

```csharp
if (Input.GetButtonDown("RecordStop"))
{
    if (Microphone.IsRecording(microphoneDevice))
    {
        audioSource.Stop();
        Microphone.End(microphoneDevice);
    }
}
```

### 4.2 Flujo completo del micrófono

1. Al iniciar la escena, `Recorder` selecciona el primer micrófono y empieza a grabar en un búfer circular de 10 segundos.
2. El usuario pulsa **R**.
3. Si el micrófono estaba detenido, se vuelve a iniciar.
4. La corrutina espera a que `Microphone.GetPosition` sea mayor que cero.
5. `AudioSource.Play()` reproduce el clip con `loop = true`, por lo que el audio se escucha en bucle.
6. El usuario pulsa **T** para detener la reproducción y la grabación.

---

## 5. Persecución y sonido de colisión

### 5.1 Persecución incansable

El Footman blanco persigue a Manolo **sin distancia de parada y sin pausas**: `HeroChase` recalcula el rumbo hacia la posición actual de Manolo en cada fotograma y aplica el desplazamiento con `MovePosition` en cada `FixedUpdate`. Aunque Manolo cambie de dirección cada dos segundos, el soldado corrige su rumbo y sigue avanzando hacia él. La combinación de:

* velocidad del Footman: `3`,
* velocidad de Manolo: `4`,
* cambios de dirección aleatorios de Manolo cada `2` segundos,

hace que la persecución sea dinámica y que el soldado no se limite a seguir una ruta fija.

### 5.2 Sonido al colisionar

El script `CollisionSound.cs` está en el objeto **Manolo** y usa el `AudioSource` de su raíz. Cuando el `CapsuleCollider` trigger de Manolo detecta al Footman (etiqueta `Hero`), reproduce el clip asignado si no hay otro sonido en curso:

```csharp
void OnTriggerEnter(Collider collider)
{
    if (!collider.gameObject.CompareTag("Hero"))
        return;

    if (!musicToPlayClip)
        return;

    if (audioSource.isPlaying)
        return;

    audioSource.clip = musicToPlayClip;
    audioSource.Play();
}
```

El clip utilizado es **`BAIFO CHIQUOTP.ogg`**, asignado en el inspector con un volumen de `0.2`. La comprobación `audioSource.isPlaying` evita que el sonido se reinicie o se solape si el Footman permanece en contacto con el trigger. Cuando el soldado vuelve a entrar después de salir, el clip puede reproducirse de nuevo.

---

## 6. Demostración del funcionamiento

Los vídeos están alojados en **Google Drive**. En cada apartado se deja el hueco del reproductor incrustado y, debajo, el enlace directo por si el visor de Markdown no permite mostrar iframes.

### 6.1 Colisión entre FootmanBlanco y Manolo

<p align="center">
  <iframe src="https://drive.google.com/file/d/1y_YFfeFltRwZNsCsDRK4BC202mR557ZX/preview" width="720" height="405" allow="autoplay" frameborder="0"></iframe>
</p>

**Vídeo:** [Colisión entre FootmanBlanco y Manolo](https://drive.google.com/file/d/1y_YFfeFltRwZNsCsDRK4BC202mR557ZX/view?usp=sharing)

*El Footman blanco alcanza a Manolo. En la escena, ese contacto dispara el sonido de colisión asociado al `AudioSource` de Manolo.*

### 6.2 Grabación del micrófono y reproducción en bucle

<p align="center">
  <iframe src="https://drive.google.com/file/d/1-YcadgqadPNARr4mogBKaqZ8AAZ13Oh3/preview" width="720" height="405" allow="autoplay" frameborder="0"></iframe>
</p>

**Vídeo:** [Grabación del micrófono y reproducción en bucle](https://drive.google.com/file/d/1-YcadgqadPNARr4mogBKaqZ8AAZ13Oh3/view?usp=sharing)

*Se pulsa `Record` (R) para escuchar lo grabado por el micrófono y el audio se mantiene en bucle hasta pulsar `RecordStop` (T).*

### 6.3 La cámara mostrada en el televisor de Manolo

<p align="center">
  <iframe src="https://drive.google.com/file/d/1tpqK_8sj2HCOBn3lKvcnTMZybhPrrcdE/preview" width="720" height="405" allow="autoplay" frameborder="0"></iframe>
</p>

**Vídeo:** [La cámara mostrada en el televisor del monstruo](https://drive.google.com/file/d/1tpqK_8sj2HCOBn3lKvcnTMZybhPrrcdE/view?usp=sharing)

*El televisor que Manolo lleva a la espalda muestra en su pantalla la imagen captada por la webcam mediante `WebCamTexture`.*

### 6.4 Demostración conjunta

<p align="center">
  <iframe src="https://drive.google.com/file/d/1QxWx_HDLFm2V6S0U1kZ5aH2Ptgw7J-2l/preview" width="720" height="405" allow="autoplay" frameborder="0"></iframe>
</p>

**Vídeo:** [Demostración conjunta de toda la práctica](https://drive.google.com/file/d/1QxWx_HDLFm2V6S0U1kZ5aH2Ptgw7J-2l/view?usp=sharing)

*Vídeo final en el que se ve la persecución, la televisión con la cámara, el sonido del micrófono en bucle y la colisión entre los dos personajes.*

---

## 7. Ejecución y resultados

### 7.1 Cómo ejecutar la práctica

1. Abrir el proyecto con **Unity 6000.5.11f1**.
2. Abrir `Assets/Scenes/SampleScene.unity`.
3. Pulsar **Play** en el editor.
4. Conceder los permisos de acceso a la cámara y al micrófono si el sistema operativo los solicita.
5. Utilizar las teclas indicadas en la siguiente tabla.

| Tecla | Eje | Acción | Respuesta esperada |
|---|---|---|---|
| **S** | `TVStart` | Encender la webcam | La imagen de la cámara aparece en la pantalla del televisor. |
| **P** | `TVStop` | Apagar la webcam | El televisor deja de mostrar la imagen en directo. |
| **X** | `TVSnapshot` | Tomar una captura | Se guarda un PNG en `Capturas/` con numeración incremental. |
| **R** | `Record` | Reproducir el micrófono | Se escucha el audio grabado y se repite en bucle. |
| **T** | `RecordStop` | Detener micrófono | Se detiene la reproducción y la grabación. |

### 7.2 Comportamiento comprobado

| Elemento | Acción | Respuesta |
|---|---|---|
| `RandomMovement` | Inicio de la escena | Manolo elige una dirección aleatoria y avanza con la animación `Walking`. |
| `RandomMovement` | Cada 2 segundos | Manolo cambia de dirección y gira suavemente hacia el nuevo rumbo. |
| `HeroChase` | Durante toda la ejecución | El Footman blanco persigue a Manolo sin detenerse y con la animación `Run`. |
| `Main Camera` | Movimiento del Footman | La cámara sigue al soldado desde atrás y mantiene a Manolo en el encuadre. |
| `TV.cs` | Pulsar S | La `WebCamTexture` se reproduce y se asigna al material de la pantalla. |
| `TV.cs` | Pulsar P | La webcam se detiene y el televisor deja de actualizar la imagen. |
| `TV.cs` | Pulsar X con la webcam encendida | Se crea un PNG en `Capturas/` con la imagen actual. |
| `Recorder` | Pulsar R | El audio del micrófono se reproduce en bucle. |
| `Recorder` | Pulsar T | Se detiene el audio y se finaliza la grabación. |
| `CollisionSound` | El Footman toca a Manolo | Se reproduce `BAIFO CHIQUOTP.ogg` una vez, sin solaparse. |

### 7.3 Observaciones

* El proyecto utiliza únicamente el **primer dispositivo** de cámara y el **primer micrófono** que devuelve Unity (`devices[0]`). Si el equipo tiene varios, se puede ampliar el script para elegirlos desde la interfaz.
* La captura solo se genera si la webcam está encendida (`webcamTexture.isPlaying`); si se pulsa **X** con el televisor apagado, el script muestra un aviso por consola y no escribe ningún archivo.
* La ruta `Application.dataPath` está pensada para ejecuciones en el editor o en una build de escritorio. En plataformas en las que el directorio de datos es de solo lectura habría que cambiar la ruta a `Application.persistentDataPath`.
* La escena usa `Rigidbody` cinemáticos para ambos personajes. Por eso el movimiento es estable y no depende de la gravedad ni de la masa; la colisión se detecta mediante el `CapsuleCollider` trigger de Manolo.

---

## Conclusión

La práctica reúne en una sola escena tres APIs de Unity que no suelen aparecer juntas: **`WebCamTexture`** para llevar la imagen de la cámara a un objeto 3D, **`Microphone`** para grabar y reproducir audio en bucle, y el sistema de **físicas y animación** para construir una persecución entre dos personajes. La televisión y los altavoces de Manolo no son elementos decorativos aislados: la pantalla recibe la textura de la webcam y el altavoz asociado al `Recorder` reproduce el audio captado por el micrófono.

La separación de responsabilidades facilita entender y ampliar el proyecto:

* `RandomMovement` solo decide hacia dónde camina Manolo.
* `HeroChase` solo calcula cómo acercarse al objetivo.
* `Recorder` solo gestiona la grabación y la reproducción del micrófono.
* `TV` solo controla la webcam, el material de la pantalla y la captura PNG.
* `CollisionSound` solo reacciona a la entrada del Footman en el trigger.

Gracias a esta división, cada comportamiento se puede probar y modificar por separado. La escena final permite comprobar de forma visual y sonora el funcionamiento conjunto de la cámara, el micrófono, la captura de imágenes y la colisión entre el Footman blanco y Manolo.
