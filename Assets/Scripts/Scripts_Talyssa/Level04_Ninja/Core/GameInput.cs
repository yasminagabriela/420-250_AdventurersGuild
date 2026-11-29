using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace AdventurersGuild
{
    /// <summary>Touches communes du niveau 4 (dialogues et interactions).</summary>
    public static class GameInput
    {
        private static Keyboard CurrentKeyboard => Keyboard.current;

        /// <summary>Passer à la phrase suivante d'un dialogue.</summary>
        public static bool Confirm => CurrentKeyboard != null && AnyPressed(
            CurrentKeyboard.enterKey, CurrentKeyboard.numpadEnterKey, CurrentKeyboard.spaceKey,
            CurrentKeyboard.eKey, CurrentKeyboard.zKey);

        /// <summary>Parler à un PNJ ou ouvrir un coffre.</summary>
        public static bool Interact => CurrentKeyboard != null && AnyPressed(
            CurrentKeyboard.eKey, CurrentKeyboard.spaceKey, CurrentKeyboard.enterKey);

        /// <summary>Vrai si au moins une des touches vient d'être appuyée.</summary>
        private static bool AnyPressed(params KeyControl[] keys)
        {
            foreach (KeyControl key in keys)
            {
                if (key.wasPressedThisFrame)
                    return true;
            }
            return false;
        }
    }
}
