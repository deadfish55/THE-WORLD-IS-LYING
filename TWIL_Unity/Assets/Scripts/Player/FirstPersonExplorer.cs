using UnityEngine;

namespace TWIL
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonExplorer : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 4.2f;
        public float sprintSpeed = 6.4f;
        public float gravity = -22f;
        public float mouseSensitivity = 1.8f;

        private CharacterController controller;
        private Camera viewCamera;
        private Light flashlight;
        private float pitch;
        private float verticalVelocity;
        private bool lightOn = true;

        public bool FlashlightOn => lightOn;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
            var pivot = new GameObject("View Pivot");
            pivot.transform.SetParent(transform, false);
            pivot.transform.localPosition = new Vector3(0f, 0.68f, 0f);
            viewCamera = pivot.AddComponent<Camera>();
            viewCamera.fieldOfView = 76f;
            viewCamera.nearClipPlane = 0.05f;
            viewCamera.farClipPlane = 180f;
            viewCamera.tag = "MainCamera";
            var lamp = new GameObject("Flashlight");
            lamp.transform.SetParent(viewCamera.transform, false);
            lamp.transform.localPosition = new Vector3(0.18f, -0.12f, 0.22f);
            flashlight = lamp.AddComponent<Light>();
            flashlight.type = LightType.Spot;
            flashlight.range = 24f;
            flashlight.spotAngle = 48f;
            flashlight.intensity = 5.5f;
            flashlight.shadows = LightShadows.Soft;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
                float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
                transform.Rotate(Vector3.up * mx);
                pitch = Mathf.Clamp(pitch - my, -82f, 82f);
                viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }

            if (Input.GetKeyDown(KeyCode.F))
            {
                lightOn = !lightOn;
                flashlight.enabled = lightOn;
            }

            float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
            Vector3 move = (transform.right * Input.GetAxisRaw("Horizontal") +
                            transform.forward * Input.GetAxisRaw("Vertical")).normalized * speed;
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
            move.y = verticalVelocity;
            controller.Move(move * Time.deltaTime);
        }
    }
}
