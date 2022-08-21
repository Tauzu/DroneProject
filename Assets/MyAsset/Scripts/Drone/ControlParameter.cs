using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ControlParameter
{
    public float target;

    protected float K;
    protected float D_P;

    protected ControlParameter(float K, float D_P)
    {
        this.K = K;
        this.D_P = D_P;
    }

    //public abstract float GetControlPower(float state, float dt_inv);
}


public class PD_Parameter : ControlParameter
{
    float error_pre = 0f;

    public PD_Parameter(float K, float D_P) : base(K, D_P)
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

        float power = ControlPower(error, dt_inv);

        this.error_pre = error;

        return power;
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
        float power = ControlPower(error, dt_inv);

        this.error_pre = error;

        return power;
    }

    float ControlPower(float error, float dt_inv)
    {
        return K * (error + D_P * (error - this.error_pre) * dt_inv );
    }

    //public float GetError()
    //{
    //    return this.error_pre;
    //}
}

public class P_D_Parameter : ControlParameter
{
    float state_pre = 0f;

    public P_D_Parameter(float K, float D_P) : base(K, D_P)
    {

    }

    public float GetControlPower(float state, float dt_inv)
    {
        float power = K * ( (target - state) - D_P * (state - state_pre) * dt_inv );

        state_pre = state;

        return power;
    }

}

public class PI_D_Parameter : ControlParameter
{
    float I_P;

    float E = 0f;

    public PI_D_Parameter(float K, float I_P, float D_P) : base(K, D_P)
    {
        this.I_P = I_P;
    }

    public void Reset()
    {
        E = 0f;
    }

    public float GetControlPower(float state, float dydt, float dt)
    {
        float error = this.target - state;

        this.E += error * dt;

        float power = K * ( error + I_P * this.E - D_P * dydt );

        return power;
    }

}
