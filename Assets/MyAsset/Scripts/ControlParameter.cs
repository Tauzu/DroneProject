using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ControlParameter
{
    public float target;

    protected float K_P;
    protected float K_D;

    protected ControlParameter(float K_P, float K_D)
    {
        this.K_P = K_P;
        this.K_D = K_D;
    }

    //public abstract float GetControlPower(float state, float dt_inv);
}


public class PD_Parameter : ControlParameter
{
    float error_pre = 0f;

    public PD_Parameter(float K_P, float K_D) : base(K_P, K_D)
    {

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

    //public float GetControlPowerWithMonitoring(float state, float dt_inv)
    //{
    //    float error = this.target - state;

    //    (float power_P, float power_D) = ControlPower(error, dt_inv);
    //    Debug.Log((error, this.error_pre, power_P, power_D));

    //    this.error_pre = error;

    //    return power_P + power_D;
    //}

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

    //public float GetError()
    //{
    //    return this.error_pre;
    //}
}

public class P_D_Parameter : ControlParameter
{
    float state_pre = 0f;

    public P_D_Parameter(float K_P, float K_D) : base(K_P, K_D)
    {

    }

    public float GetControlPower(float state, float dt_inv)
    {
        float power = K_P * (target - state) - K_D * (state - state_pre) * dt_inv;

        state_pre = state;

        return power;
    }

}

public class PI_D_Parameter : ControlParameter
{
    float K_I;

    float E = 0f;

    public PI_D_Parameter(float K_P, float K_I, float K_D) : base(K_P, K_D)
    {
        this.K_I = K_I;
    }

    //public void Reset(float state)
    //{
    //    this.target = state;
    //    this.error_pre = 0f;

    //    Debug.Log(this.target);
    //}

    public float GetControlPower(float state, float dydt, float dt)
    {
        float error = this.target - state;

        this.E += error * dt;

        float power = K_P * error + K_I * this.E - K_D * dydt;

        return power;
    }

}
