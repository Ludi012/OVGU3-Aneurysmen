# Labeled artery models for Unity

This package contains cerebral vessel models (OBJ, coordinates in mm) where the arteries have
been named, plus a Unity script that shows the names as 3D labels you can turn on and off.

## Contents

```
Models/<artery>/*.obj           labeled cases, one folder per artery type
Models/*/<model>_annotations.csv   the same names as a table (name, x, y, z)
Scripts/ArteryLabels.cs         Unity script
```

Each OBJ contains:

- `vessel`: the vessel surface.
- `LBL_<name>` (e.g. `LBL_Basilar_Artery`): one small sphere per artery name, placed on that artery.

## Setup (about 2 minutes)

1. Copy `Scripts/ArteryLabels.cs` into your project's `Assets` folder.
2. If Unity asks for it, import TextMeshPro: *Window → TextMeshPro → Import TMP Essential Resources*.
3. Drag the `.obj` files you want into `Assets`, then drag one into the scene.
4. Select the model's root object and click *Add Component → Artery Labels*.
5. Press Play. Every artery name appears above its sphere, facing the camera, with a line pointing to it.

## Showing and hiding the labels

| Method | How |
|---|---|
| Keyboard | Press **L** (change it in *Toggle Key*). Works with the old Input Manager and the new Input System. |
| UI Toggle | *On Value Changed (Boolean)* → the model → `ArteryLabels.ShowLabels` (dynamic bool). |
| UI Button | *On Click* → the model → `ArteryLabels.ToggleLabels`. |
| VR or your own code | `GetComponent<ArteryLabels>().ToggleLabels();` |
| A single label | `GetComponent<ArteryLabels>().SetLabelVisible("Basilar Artery", false);` |

## Inspector options

- **Hide Markers With Labels**: the small spheres disappear together with the names.
- **Visible On Start**: labels on or off when the scene starts.
- **Text Height / Label Offset**: size and distance of the labels, relative to the model size.
- **Always On Top**: labels are never hidden behind vessels.
- **Draw Leader Line / Color By Name**: the line from the label to the sphere and its color.
- Right-click the component → **Rebuild labels** after re-importing an OBJ.

## Notes

- Unity's OBJ importer mirrors the X axis and may rescale the model. The labels sit on the
  imported spheres, so they always end up in the right place.
- In HDRP the leader line may render pink. Uncheck *Draw Leader Line* if that happens.
- The script has not been run in Unity yet. If anything shows up in the Console, please
  send the message back.
- Updated models: replace the `.obj` in `Assets` and use *Rebuild labels*.
