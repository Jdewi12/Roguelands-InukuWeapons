using GadgetCore.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace InukuWeapons.Scripts
{
    public class CursorHomingProj : MonoBehaviour
    {
        static FieldInfo projDirField = typeof(Projectile).GetField("dir", BindingFlags.NonPublic | BindingFlags.Instance);
        static FieldInfo projBurstingField = typeof(Projectile).GetField("bursting", BindingFlags.NonPublic | BindingFlags.Instance);
        Projectile projScript;
        bool bursting = true;
        Vector3 projVel;
        float projMaxSpeed;
        const float MaxRadiansPerSec = 3.6f;
        //const float MaxAccelPerSec = 60f;

        public void Awake()
        {
            projScript = GetComponent<Projectile>();
            projScript.deathTimer = 1.7f; // todo: This needs to run before Projectile.Awake; is it?
            projScript.nohideoncontact = true; // piercing
            //InukuWeapons.Log("old speed: " + projScript.speed);
            projScript.speed = 40f;
        }

        public void Update()
        {
            if(bursting)
            {
                //InukuWeapons.Log("Is bursting");
                bursting = (bool)projBurstingField.GetValue(projScript);
                if(!bursting) // stopped bursting this frame
                {
                    projMaxSpeed = projScript.speed;
                    //InukuWeapons.Log("Max Speed: " + projScript.speed.ToString());
                    // option 1: Goes straight to mouse cursor when bursting finishes
                    projVel = (Vector3)projDirField.GetValue(projScript) * projMaxSpeed;
                    // option 2: Starts with bursting dir then rotates to mouse cursor
                    //projVel = ((Vector2)(transform.position) - (Vector2)(InstanceTracker.PlayerScript.transform.position)).normalized * projMaxSpeed;
                    // option 3: Starts with no velocity
                    // (do nothing)
                }
                else
                {
                    return;
                }
                //InukuWeapons.Log("Finished bursting");
            }
            //InukuWeapons.Log("init: " + typeof(Projectile).GetField("init", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(projScript));
            //InukuWeapons.Log("Not bursting");
            Vector2 mPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 targetVel = (mPos - (Vector2)transform.position).normalized * projMaxSpeed;
            //InukuWeapons.Log("Target spd: " + targetVel.magnitude.ToString());
            //Vector2 diff = targetVel - projVel; // how much we want to change projVel by to get to target
            //float maxChange = MaxAccelPerSec * Time.deltaTime; // max accel per second multiplied by dt
            //if(diff.magnitude <= maxChange)
            //    projVel = targetVel;
            //else
            //    projVel += (diff.normalized * maxChange);
            /* Behaviour 1 (allow projectile to slow down like a regular staff projectile):
            float speed = projVel.magnitude;
            if(speed > projMaxSpeed)
            {
                projVel = projVel / speed * projMaxSpeed;
                speed = projMaxSpeed;
            }
            //InukuWeapons.Log("New spd: " + speed.ToString());
            //InukuWeapons.Log("New vel: " + projVel.x +"," + projVel.y);
            //InukuWeapons.Log("Almost done");
            projDirField.SetValue(projScript, (Vector3)projVel);
            projScript.speed = speed;
            */
            /* Behaviour 2 (maintain max speed but move towards mouse):
            projVel = projVel.normalized * projMaxSpeed;
            projDirField.SetValue(projScript, (Vector3)projVel);
            projScript.speed = projMaxSpeed;
            */
            /* Behaviour 3 (rotate movement vector towards mouse)
            float maxRadiansDelta = MaxRadiansPerSec * Time.deltaTime;
            projVel = Vector3.RotateTowards(projVel, targetVel, maxRadiansDelta, 0f);
            projDirField.SetValue(projScript, projVel);
            projScript.speed = projMaxSpeed;
            */

            /* Behaviour 4 (rotate movement vector to match vector from player to mouse)
            float maxRadiansDelta = MaxRadiansPerSec * Time.deltaTime;
            Vector2 targetVel = (mPos - (Vector2)InstanceTracker.PlayerScript.transform.position).normalized * projMaxSpeed;
            projVel = Vector3.RotateTowards(projVel, targetVel, maxRadiansDelta, 0f);
            projDirField.SetValue(projScript, projVel);
            projScript.speed = projMaxSpeed;
            */

            // Behaviour 3 (rotate movement vector towards mouse with reduced multiplier when past cursor)
            float angleDiff = Vector3.Angle(projVel, targetVel);
            float mult = 1f;
            if(angleDiff > 90f)
            {
                mult = (180f - angleDiff) / 90f; // full mult when cursor is 90 deg from proj dir; no mult when cursor is fully behind proj dir.
            }
            float maxRadiansDelta = mult * MaxRadiansPerSec * Time.deltaTime;
            projVel = Vector3.RotateTowards(projVel, targetVel, maxRadiansDelta, 0f);
            projDirField.SetValue(projScript, projVel);
            projScript.speed = projMaxSpeed;

            //InukuWeapons.Log("Sanity spd: " + projScript.speed.ToString());
            //InukuWeapons.Log("Sanity vel: " + ((Vector3)projDirField.GetValue(projScript)).x + "," + ((Vector3)projDirField.GetValue(projScript)).y);
            //InukuWeapons.Log("Done");
        }
    }
}
