using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;

namespace UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets
{
    public class DynamicMoveProvider : ContinuousMoveProvider
    {
        public enum MovementDirection
        {
            HeadRelative,
            HandRelative,
        }

        [Space, Header("Movement Direction")]
        [SerializeField] Transform m_HeadTransform;
        public Transform headTransform { get => m_HeadTransform; set => m_HeadTransform = value; }

        [SerializeField] Transform m_LeftControllerTransform;
        public Transform leftControllerTransform { get => m_LeftControllerTransform; set => m_LeftControllerTransform = value; }

        [SerializeField] Transform m_RightControllerTransform;
        public Transform rightControllerTransform { get => m_RightControllerTransform; set => m_RightControllerTransform = value; }

        [SerializeField] MovementDirection m_LeftHandMovementDirection;
        public MovementDirection leftHandMovementDirection { get => m_LeftHandMovementDirection; set => m_LeftHandMovementDirection = value; }

        [SerializeField] MovementDirection m_RightHandMovementDirection;
        public MovementDirection rightHandMovementDirection { get => m_RightHandMovementDirection; set => m_RightHandMovementDirection = value; }

        Transform m_CombinedTransform;
        Pose m_LeftMovementPose = Pose.identity;
        Pose m_RightMovementPose = Pose.identity;

        [Header("Gradual Acceleration Settings")]
        private float moveStartTime = 0f;
        private float currentSpeed = 0f;

        [SerializeField] private float minSpeed = 0.5f;
        [SerializeField] private float maxSpeed = 3f;
        [SerializeField] private float accelerationTime = 2f;

        [Header("UI Display")]
        [SerializeField] private Text speedText;

        [Header("Tunneling Vignette Control")]
        [SerializeField] private TunnelingVignetteController vignetteController;
        [SerializeField] private float minAperture = 0.8f; // wide tunnel (slow)
        [SerializeField] private float maxAperture = 0.4f; // narrow tunnel (fast)

        [Header("Optional: Manual Slider Override")]
        [SerializeField] private Slider apertureSlider;

        protected override void Awake()
        {
            base.Awake();

            // 🔧 Assign vignette controller automatically if not set

            if (vignetteController != null)
            {
                float normalizedSpeed = Mathf.InverseLerp(minSpeed, maxSpeed, currentSpeed);
                float dynamicAperture = Mathf.Lerp(minAperture, maxAperture, normalizedSpeed);

                if (apertureSlider != null)
                {
                    // Cap the aperture so it never exceeds the slider's value
                    dynamicAperture = Mathf.Min(dynamicAperture, apertureSlider.value);
                }

                vignetteController.defaultParameters.apertureSize = dynamicAperture;
            }


            m_CombinedTransform = new GameObject("[Dynamic Move Provider] Combined Forward Source").transform;
            m_CombinedTransform.SetParent(transform, false);
            m_CombinedTransform.localPosition = Vector3.zero;
            m_CombinedTransform.localRotation = Quaternion.identity;

            forwardSource = m_CombinedTransform;
        }

        protected override Vector3 ComputeDesiredMove(Vector2 input)
        {
            if (input == Vector2.zero)
            {
                moveStartTime = 0f;
                currentSpeed = minSpeed;

                if (speedText != null)
                    speedText.text = "Speed: 0.00 m/s";

                if (vignetteController != null)
                {
                    float aperture = (apertureSlider != null) ? apertureSlider.value : minAperture;
                    vignetteController.defaultParameters.apertureSize = aperture;
                }

                return Vector3.zero;
            }

            if (m_HeadTransform == null)
            {
                var xrOrigin = mediator.xrOrigin;
                if (xrOrigin != null)
                {
                    var xrCamera = xrOrigin.Camera;
                    if (xrCamera != null)
                        m_HeadTransform = xrCamera.transform;
                }
            }

            switch (m_LeftHandMovementDirection)
            {
                case MovementDirection.HeadRelative:
                    if (m_HeadTransform != null)
                        m_LeftMovementPose = m_HeadTransform.GetWorldPose();
                    break;
                case MovementDirection.HandRelative:
                    if (m_LeftControllerTransform != null)
                        m_LeftMovementPose = m_LeftControllerTransform.GetWorldPose();
                    break;
            }

            switch (m_RightHandMovementDirection)
            {
                case MovementDirection.HeadRelative:
                    if (m_HeadTransform != null)
                        m_RightMovementPose = m_HeadTransform.GetWorldPose();
                    break;
                case MovementDirection.HandRelative:
                    if (m_RightControllerTransform != null)
                        m_RightMovementPose = m_RightControllerTransform.GetWorldPose();
                    break;
            }

            var leftHandValue = leftHandMoveInput.ReadValue();
            var rightHandValue = rightHandMoveInput.ReadValue();

            var totalSqrMagnitude = leftHandValue.sqrMagnitude + rightHandValue.sqrMagnitude;
            var leftHandBlend = 0.5f;
            if (totalSqrMagnitude > Mathf.Epsilon)
                leftHandBlend = leftHandValue.sqrMagnitude / totalSqrMagnitude;

            var combinedPosition = Vector3.Lerp(m_RightMovementPose.position, m_LeftMovementPose.position, leftHandBlend);
            var combinedRotation = Quaternion.Slerp(m_RightMovementPose.rotation, m_LeftMovementPose.rotation, leftHandBlend);
            m_CombinedTransform.SetPositionAndRotation(combinedPosition, combinedRotation);

            // Gradual acceleration
            if (moveStartTime == 0f)
                moveStartTime = Time.time;

            float timeHeld = Time.time - moveStartTime;
            float t = Mathf.Clamp01(timeHeld / accelerationTime);
            currentSpeed = Mathf.Lerp(minSpeed, maxSpeed, t);

            if (speedText != null)
                speedText.text = $"Speed: {currentSpeed:F2} m/s";

            if (vignetteController != null)
            {
                float aperture;
                if (apertureSlider != null)
                {
                    aperture = apertureSlider.value;
                }
                else
                {
                    float normalizedSpeed = Mathf.InverseLerp(minSpeed, maxSpeed, currentSpeed);
                    aperture = Mathf.Lerp(minAperture, maxAperture, normalizedSpeed);
                }

                vignetteController.defaultParameters.apertureSize = aperture;
            }

            Vector3 direction = forwardSource.forward * input.y + forwardSource.right * input.x;
            return currentSpeed * Time.deltaTime * ProjectDirectionOnPlane(direction, Vector3.up);
        }

        private Vector3 ProjectDirectionOnPlane(Vector3 direction, Vector3 planeNormal)
        {
            return Vector3.ProjectOnPlane(direction, planeNormal).normalized;
        }
    }
}


//myprojj