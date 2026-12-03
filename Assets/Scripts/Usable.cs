using UnityEngine;

// Всё, с чем можно взаимодействовать по клавише E.
public abstract class Usable : MonoBehaviour
{
    public abstract string Hint();
    public abstract void Use();
}
