using UnityEngine;
using UnityEngine.InputSystem;

namespace CoinRunner
{
    /// <summary>
    /// Перемещение игрока по плоскости: ходьба, бег (Shift), поворот по направлению движения,
    /// частицы пыли при движении и обработка столкновения с взрывной бочкой.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerHealth))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Скорость")]
        public float walkSpeed = 4f;
        public float sprintSpeed = 7f;
        public float turnSpeed = 12f;
        public float gravity = -20f;

        [Header("Частицы движения")]
        public ParticleSystem moveParticles;

        private CharacterController _controller;
        private Vector3 _verticalVelocity;
        private bool _isDead;

        /// <summary>Текущая скорость игрока (м/с). Используется для оценки силы удара о бочку.</summary>
        public float CurrentSpeed { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();

            if (moveParticles != null)
            {
                moveParticles.Play();
                ParticleSystem.EmissionModule emission = moveParticles.emission;
                emission.rateOverTime = 0f;
            }
        }

        public void SetDead(bool dead)
        {
            _isDead = dead;
            CurrentSpeed = 0f;

            if (moveParticles != null)
            {
                ParticleSystem.EmissionModule emission = moveParticles.emission;
                emission.rateOverTime = 0f;
            }
        }

        private void Update()
        {
            if (_isDead)
            {
                return;
            }

            Vector2 input = Vector2.zero;
            bool sprint = false;

            Keyboard keyboard = Keyboard.current;

            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                {
                    input.x -= 1f;
                }

                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                {
                    input.x += 1f;
                }

                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                {
                    input.y -= 1f;
                }

                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                {
                    input.y += 1f;
                }

                sprint = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            }

            Gamepad gamepad = Gamepad.current;

            if (gamepad != null)
            {
                Vector2 stick = gamepad.leftStick.ReadValue();

                if (stick.sqrMagnitude > 0.01f)
                {
                    input += stick;
                }

                sprint |= gamepad.rightTrigger.ReadValue() > 0.5f;
            }

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            float speed = (sprint ? sprintSpeed : walkSpeed) * input.magnitude;
            CurrentSpeed = speed;

            Vector3 move = new Vector3(input.x, 0f, input.y);

            if (move.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }

            if (_controller.isGrounded && _verticalVelocity.y < 0f)
            {
                _verticalVelocity.y = -2f;
            }

            _verticalVelocity.y += gravity * Time.deltaTime;

            Vector3 velocity = move * speed + Vector3.up * _verticalVelocity.y;
            _controller.Move(velocity * Time.deltaTime);

            UpdateParticles(input.sqrMagnitude > 0.0001f);
        }

        private void UpdateParticles(bool moving)
        {
            if (moveParticles == null)
            {
                return;
            }

            ParticleSystem.EmissionModule emission = moveParticles.emission;
            emission.rateOverTime = moving ? 30f : 0f;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (_isDead)
            {
                return;
            }

            ExplosiveBarrel barrel = hit.collider.GetComponentInParent<ExplosiveBarrel>();

            if (barrel != null && CurrentSpeed >= barrel.minImpactSpeed)
            {
                barrel.Explode(GetComponent<PlayerHealth>());
            }
        }
    }
}
