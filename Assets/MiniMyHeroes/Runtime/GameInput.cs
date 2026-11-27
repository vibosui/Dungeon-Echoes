using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace MiniMyHeroes {
    public static class GameInput {
        public static Vector2 Move {
            get {
                #if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                if (k == null) return Vector2.zero;
                return new Vector2((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0), (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0)).normalized;
                #else
                return new Vector2((Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0),(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0)).normalized;
                #endif
            }
        }
        public static Vector2 Mouse {
            get {
                #if ENABLE_INPUT_SYSTEM
                return MouseDevicePosition();
                #else
                return Input.mousePosition;
                #endif
            }
        }
        #if ENABLE_INPUT_SYSTEM
        static Vector2 MouseDevicePosition() => UnityEngine.InputSystem.Mouse.current == null ? new Vector2(Screen.width/2f, Screen.height/2f) : UnityEngine.InputSystem.Mouse.current.position.ReadValue();
        #endif
        public static bool Basic {
            get {
                #if ENABLE_INPUT_SYSTEM
                return UnityEngine.InputSystem.Mouse.current?.leftButton.isPressed ?? false;
                #else
                return Input.GetMouseButton(0);
                #endif
            }
        }
        public static bool Heal {
            get {
                #if ENABLE_INPUT_SYSTEM
                return Keyboard.current?.qKey.wasPressedThisFrame ?? false;
                #else
                return Input.GetKeyDown(KeyCode.Q);
                #endif
            }
        }
        public static bool Combo {
            get {
                #if ENABLE_INPUT_SYSTEM
                return (Keyboard.current?.eKey.wasPressedThisFrame ?? false) || (UnityEngine.InputSystem.Mouse.current?.rightButton.wasPressedThisFrame ?? false);
                #else
                return Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(1);
                #endif
            }
        }
        public static int Choice {
            get {
                #if ENABLE_INPUT_SYSTEM
                var k=Keyboard.current;
                if(k==null)return 0;
                if(k.digit1Key.wasPressedThisFrame)return 1;
                if(k.digit2Key.wasPressedThisFrame)return 2;
                if(k.digit3Key.wasPressedThisFrame)return 3;
                #else
                if(Input.GetKeyDown(KeyCode.Alpha1))return 1;
                if(Input.GetKeyDown(KeyCode.Alpha2))return 2;
                if(Input.GetKeyDown(KeyCode.Alpha3))return 3;
                #endif
                return 0;
            }
        }
        public static bool Restart {
            get {
                #if ENABLE_INPUT_SYSTEM
                return Keyboard.current?.rKey.wasPressedThisFrame ?? false;
                #else
                return Input.GetKeyDown(KeyCode.R);
                #endif
            }
        }
    }
}
