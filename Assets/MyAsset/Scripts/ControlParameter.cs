using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PD_Parameter
{
    public float target;

    float K_P;
    float K_D;

    float error_pre = 0f;

    public PD_Parameter(float K_P, float K_D)
    {
        this.K_P = K_P;
        this.K_D = K_D;
    }

    //public void Reset(float state)
    //{
    //    this.target = state;
    //    this.error_pre = 0f;

    //    Debug.Log(this.target);
    //}

    public float GetControlPower(float state, float dt_inv)
    {
        float error = this.target - state;

        (float power_P, float power_D) = ControlPower(error, dt_inv);

        this.error_pre = error;

        return power_P + power_D;
    }

    public float GetControlPowerWithMonitoring(float state, float dt_inv)
    {
        float error = this.target - state;

        (float power_P, float power_D) = ControlPower(error, dt_inv);
        Debug.Log((error, this.error_pre, power_P, power_D));

        this.error_pre = error;

        return power_P + power_D;
    }

    public float GetControlPowerWithError(float error, float dt_inv)
    {
        (float power_P, float power_D) = ControlPower(error, dt_inv);

        this.error_pre = error;

        return power_P + power_D;
    }

    (float, float) ControlPower(float error, float dt_inv)
    {
        return( K_P * error, K_D * (error - this.error_pre) * dt_inv );
    }

    public float GetError()
    {
        return this.error_pre;
    }
}

public class PID_Parameter
{
    public float target;

    float K_P;
    float K_I;
    float K_D;

    float E = 0f;

    public PID_Parameter(float K_P, float K_I, float K_D)
    {
        this.K_P = K_P;
        this.K_I = K_I;
        this.K_D = K_D;
    }

    //public void Reset(float state)
    //{
    //    this.target = state;
    //    this.error_pre = 0f;

    //    Debug.Log(this.target);
    //}

    public float GetControlPower(float state, float dedt, float dt)
    {
        float error = this.target - state;

        this.E += error * dt;

        float power = K_P * error + K_I * this.E + K_D * dedt;

        return power;
    }

}
