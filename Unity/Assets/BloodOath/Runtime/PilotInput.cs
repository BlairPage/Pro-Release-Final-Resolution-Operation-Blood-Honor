using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodOath
{
    public struct PilotFrame
    {
        public Vector2 Move,Aim;
        public bool ManualAim,Fire,Boost,Cloak,WingPressed,PulsePressed,PausePressed,Gamepad;
    }
    public static class PilotInput
    {
        public static PilotFrame Sample(Camera cam,Vector2 ship)
        {
            var f=new PilotFrame();var k=Keyboard.current;var g=Gamepad.current;var m=Mouse.current;
            if(k!=null){
                f.Move=new Vector2((k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0),(k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0));
                f.Fire=k.spaceKey.isPressed;f.Boost=k.leftShiftKey.isPressed||k.rightShiftKey.isPressed;f.Cloak=k.cKey.isPressed;f.WingPressed=k.qKey.wasPressedThisFrame;f.PulsePressed=k.eKey.wasPressedThisFrame;f.PausePressed=k.escapeKey.wasPressedThisFrame||k.pKey.wasPressedThisFrame;
            }
            if(m!=null&&m.leftButton.isPressed){
                var ray=cam.ScreenPointToRay(m.position.ReadValue());
                if(new Plane(Vector3.up,new Vector3(0,.65f,0)).Raycast(ray,out float t)){
                    var hit=ray.GetPoint(t);f.Aim=new Vector2(hit.x,hit.z)-ship;f.ManualAim=f.Aim.sqrMagnitude>.01f;f.Fire=true;
                }
            }
            if(g!=null){
                var move=g.leftStick.ReadValue();var aim=g.rightStick.ReadValue();
                if(move.sqrMagnitude>.025f){f.Move=move;f.Gamepad=true;}
                if(aim.sqrMagnitude>.09f){f.Aim=aim;f.ManualAim=true;f.Gamepad=true;}
                f.Fire|=g.rightTrigger.isPressed||g.buttonSouth.isPressed;f.Boost|=g.leftShoulder.isPressed;f.Cloak|=g.buttonEast.isPressed;f.WingPressed|=g.buttonWest.wasPressedThisFrame;f.PulsePressed|=g.buttonNorth.wasPressedThisFrame;f.PausePressed|=g.startButton.wasPressedThisFrame;
            }
            f.Move=Vector2.ClampMagnitude(f.Move,1);return f;
        }
    }
}
