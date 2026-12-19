Depending on the module used, might require: UniTask, Better UI, DOTween Pro, Addressables, Localization, Input System

## Inspector attributes

`Evbishop.Runtime.Inspector` has the attributes the other modules use. Reference the assembly in your asmdef to use them.

| Attribute | What it does |
|---|---|
| `[ShowIf(member, values...)]` | Shows the field only when the member equals one of the values, or is true when none are given |
| `[ReadOnly]` | Greys the field out |
| `[LabelText(text)]` | Replaces the label |
| `[PreviewField(size)]` | Draws a `Sprite` or `Texture2D` field as a thumbnail |
| `[MinMaxSlider(min, max)]` | Draws a `Vector2Int` as a range slider |
| `[OnValueChanged(method)]` | Calls a parameterless method after the field is edited in the inspector |
| `[SubclassSelector]` | Draws a `[SerializeReference]` list with a menu of the concrete subclasses |
| `[Column(index)]` | Puts fields of a `[SerializeReference]` list entry side by side |
| `[FoldoutGroup(name)]` | Moves top-level fields into a foldout |
| `[Button]` | Shows a method as a button; `PlayModeOnly = true` hides it outside Play mode |
| `[ShowInInspector(size)]` | Shows a property's value or texture |
| `[AutoPopulate(folder)]` | Keeps a list of assets filled from a folder |

`FoldoutGroup`, `Button` and `ShowInInspector` don't work on classes that have their own custom editor.

## Modules system

Modules are stored with `[SerializeReference]`. Every module class, its abstract bases and every `ModulesSystem<T>` subclass needs its own `[Serializable]`, or Unity drops the data without an error.

## Upgrading to 1.5

Module lists and other data that Odin serialized in 1.4 and earlier aren't migrated. Write down the modules on each `UIContainer`, `UIButton` and similar component before upgrading, then add them again in the inspector.
