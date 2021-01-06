using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    private bool m_isPlayer;
    [SerializeField] private bool m_isBackDriveSwitchedOn;
    [SerializeField] private bool m_isFrontDriveSwitchedOn;
    private Rigidbody2D m_rigidbody2D;
    private PolygonCollider2D m_carcass;
    private WheelJoint2D m_backDrive;
    private WheelJoint2D m_frontDrive;
    private bool m_isBackDriveAvailable;
    private bool m_isFrontDriveAvailable;
    [SerializeField] private CircleCollider2D m_backWheel;
    [SerializeField] private CircleCollider2D m_frontWheel;
    [SerializeField] private CircleCollider2D m_backTire;
    [SerializeField] private CircleCollider2D m_frontTire;
    [NonSerialized] public bool m_isGasON;
    private JointMotor2D m_backJointMotor2D = new JointMotor2D();
    private JointMotor2D m_frontJointMotor2D = new JointMotor2D();
    private bool m_isBrake;

    [Header("Specifications")]
    [SerializeField] private Vector2 m_centerOfMassOffset;//0.5; -0.25
    [SerializeField] private float m_motorSpeed;//1000
    [SerializeField] private float m_baseTorque;//2
    [SerializeField] private float m_maxAngularVelocityForRotationOnGround;//15
    [SerializeField] private float m_torqueOnGround;//50
    [SerializeField] private float m_helpUpForceOnGround;//100

    void Start()
    {
        m_isPlayer = CompareTag("Player");

        m_rigidbody2D = GetComponent<Rigidbody2D>();
        //m_carcass = GetComponent<CompositeCollider2D>();
        m_carcass = GetComponent<PolygonCollider2D>();

        WheelJoint2D[] wheelJoint2Ds = GetComponents<WheelJoint2D>();
        m_backDrive = wheelJoint2Ds[0];
        m_frontDrive = wheelJoint2Ds[1];

        m_rigidbody2D.centerOfMass = m_centerOfMassOffset;
        m_backJointMotor2D.motorSpeed = 0;
        m_backJointMotor2D.maxMotorTorque = 10000;//
        m_frontJointMotor2D.motorSpeed = 0;
        m_frontJointMotor2D.maxMotorTorque = 10000;//
        m_backDrive.motor = m_backJointMotor2D;
        m_frontDrive.motor = m_frontJointMotor2D;
        m_backDrive.useMotor = true;
        m_frontDrive.useMotor = true;
        m_isBrake = true;
        
        //UIManager.m_OnHelpButtonClick.AddListener(Help);
        GameController.Instance.m_OnGameEnd.AddListener(StopControl);
        TapDetector.m_OnFirstTap.AddListener(RemoveBrake);
    }

    private void OnDestroy()
    {
        //UIManager.m_OnHelpButtonClick.RemoveListener(Help);
        GameController.Instance.m_OnGameEnd.RemoveListener(StopControl);
        TapDetector.m_OnFirstTap.RemoveListener(RemoveBrake);
    }

    private void FixedUpdate()
    {
        CheckDrivesAvailability();

        if (!CheckAbilityToMove())
        {
            if (m_isPlayer && !GameController.Instance.m_isGameEnd)
            {
                GameController.Instance.m_OnGameEnd.Invoke(false);
            }
            return;
        }

        if (m_isBrake)
        {
            return;
        }

        Move();
        Rotate();
    }

    private void CheckDrivesAvailability()
    {
        m_isBackDriveAvailable = m_isBackDriveSwitchedOn && m_backDrive != null;
        m_isFrontDriveAvailable = m_isFrontDriveSwitchedOn && m_frontDrive != null;
    }

    private bool CheckAbilityToMove()
    {
        return m_isBackDriveAvailable || m_isFrontDriveAvailable;        
    }

    private void Move()
    {
        if (m_isBackDriveAvailable)
        {
            m_backDrive.useMotor = m_isGasON;
        }
        if (m_isFrontDriveAvailable)
        {
            m_frontDrive.useMotor = m_isGasON;
        }
    }

    private void Rotate()
    {
        if (!CheckContactDriveWheelWithGround())
        {
            if (m_isGasON)
            {
                m_rigidbody2D.AddTorque(m_baseTorque * Time.fixedDeltaTime * m_rigidbody2D.mass, ForceMode2D.Impulse);
                
                if (m_carcass.IsTouchingLayers() && (m_rigidbody2D.angularVelocity < m_maxAngularVelocityForRotationOnGround))
                {
                    m_rigidbody2D.AddTorque(m_torqueOnGround * Time.fixedDeltaTime * m_rigidbody2D.mass, ForceMode2D.Impulse);
                    m_rigidbody2D.AddForce(m_helpUpForceOnGround * m_rigidbody2D.mass * Vector2.up * Time.fixedDeltaTime, ForceMode2D.Impulse);
                }
            }
            else
            {
                m_rigidbody2D.AddTorque(- m_baseTorque * Time.fixedDeltaTime * m_rigidbody2D.mass, ForceMode2D.Impulse);
            }
        }
    }

    public bool CheckContactDriveWheelWithGround()
    {
        return (m_isBackDriveAvailable && (m_backWheel.IsTouchingLayers() || m_backTire.IsTouchingLayers()))
            || (m_isFrontDriveAvailable && (m_frontWheel.IsTouchingLayers() || m_frontTire.IsTouchingLayers()));        
    }

    private void Help()//temp
    {
        //m_rigidbody2D.AddForce(10 * m_rigidbody2D.mass * Vector2.up, ForceMode2D.Impulse);
        transform.Translate(Vector2.up, Space.World);
    }

    private void StopControl(bool isWin)
    {
        m_isGasON = false;
    }

    private void RemoveBrake()
    {
        m_backJointMotor2D.motorSpeed = - m_motorSpeed;
        m_frontJointMotor2D.motorSpeed = - m_motorSpeed;
        m_backDrive.motor = m_backJointMotor2D;
        m_frontDrive.motor = m_frontJointMotor2D;
        m_backDrive.useMotor = false;
        m_frontDrive.useMotor = false;
        m_isBrake = false;
    }

    private void OnJointBreak2D(Joint2D joint)
    {
        joint.connectedBody.transform.SetParent(null);

        joint.connectedBody.GetComponent<Wheel>().SetSortingLayerForDetachedWheel();
    }
}
