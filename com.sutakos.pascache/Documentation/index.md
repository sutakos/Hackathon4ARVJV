# PasCache

PasCache hides or shrinks objects that block the view (walls, roofs, trees...), with a smooth animation.

The package has two parts:

- **HideableObject**: the effect. Put it on the object to hide.
- **Triggers**: they decide *when* to hide. Use the ones provided, or call `Hide()`, `Show()` or `Toggle()` from anything else.

## Installation

1. Open **Window > Package Manager**.
2. Click **+ > Install package from git URL...** and paste:

```
https://github.com/sutakos/Hackathon4ARVJV.git?path=/com.sutakos.pascache
```

3. To get the demo, select **PasCache**, open the **Samples** tab and click **Import** next to **Demo**.

![Importing the demo sample](images/sample_import.png)

The demo uses URP and the Input System. If Unity asks to import **TMP Essentials**, accept.

## Quick start

1. Set the object's material **Surface Type** to **Transparent**. Opaque objects never react.
2. Add **Add Component > PasCache > Hideable Object** to the object.
3. Add a trigger, for example **PasCache > Triggers > Occlusion Detector** on the camera, and drag the player into **Targets**.
4. Press Play.

## HideableObject

![HideableObject in the Inspector](images/hideable_inspector.png)

| Setting | What it does |
|---|---|
| Mode | **Opacity**: the object fades. **Scale**: the object shrinks down to the ground. |
| Hidden Opacity | Opacity when hidden (Opacity mode). |
| Hidden Height | Height when hidden, `0.1` = 10% (Scale mode). |
| Hide From Camera | Lets the Occlusion Detector hide this object. Uncheck it for objects driven by another trigger. |
| Cast Shadows | Forces a shadow on a Transparent material (visible in Play mode). |
| Duration | Length of the transition, in seconds. |
| Curve | Shape of the transition. |
| On Hide / On Show | Events called when the object starts hiding or showing (sound, VFX...). |

In Scale mode, the BoxCollider keeps its original size, so the object still blocks the player.

## Triggers

### Occlusion Detector

Put it on the camera and add the player to **Targets**. Every HideableObject between the camera and a target is hidden, if its **Hide From Camera** box is checked.

![Occlusion Detector on the camera](images/occlusion_detector.png)

### Hide Trigger Zone

Hides objects while the player is inside a zone. Example: the roof of a house.

1. Create an object with a **Box Collider** and check **Is Trigger**.
2. Add **PasCache > Triggers > Hide Trigger Zone**.
3. Drag the player into **Player** and the objects into **Objects To Hide**.

The player needs a **Rigidbody** for the zone to detect it.

### UI Button (no code)

On the Button, in **On Click ()**, click **+**, drag the object and choose **HideableObject > Toggle ()**.

### Your own trigger

```csharp
using UnityEngine;
using Sutakos.PasCache;

public class MyTrigger : MonoBehaviour
{
    public HideableObject target;

    private void OnTriggerEnter(Collider other) => target.Hide();
    private void OnTriggerExit(Collider other) => target.Show();
}
```

## Known limitations

- Objects need a **Transparent** material to react.
- In Opacity mode, the shadow stays visible while the object fades.
- Made for **static** objects: the effect resets the object's position and scale.
- Scale mode only compensates **BoxCollider**.
- If two triggers drive the same object, the last call wins. Use **Hide From Camera** to keep them apart.

## Requirements

- Unity 6.3 or newer
- Input System (installed automatically, used by the demo)
