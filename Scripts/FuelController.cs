using UnityEngine;
using UnityEngine.UI;

public class FuelController : MonoBehaviour
{
    public static FuelController instance; // Singleton để gọi FuelController từ nơi khác

    [Header("Xăng")]
    [SerializeField, Range(0.1f, 5f)] private float _fuelDrainSpeed = 1f; // Tốc độ tiêu hao xăng mỗi giây
    [SerializeField] private Image _fuelImage; // Hình ảnh UI hiển thị mức xăng (Image dạng Filled)
    [SerializeField] private float _maxFuelAmount = 100f; // Lượng xăng tối đa
    [SerializeField] private Gradient _fuelGradient; // Màu gradient cho mức xăng (xanh -> đỏ)
    private float currentFuel; // Xăng hiện tại

    [Header("Xe")]
    [SerializeField] private Rigidbody2D playerRb; // Rigidbody2D của xe để kiểm tra vận tốc

    [Header("Game Over")]
    public GameUIManager uiManager; // Tham chiếu tới UI quản lý Game Over

    private bool isOutOfFuel = false; // Cờ kiểm tra xe đã hết xăng chưa

    private void Awake()
    {
        // Thiết lập Singleton
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        // Khởi tạo mức xăng ban đầu và cập nhật UI
        currentFuel = _maxFuelAmount;
        UpdateUI();
    }

    private void Update()
    {
        // Nếu đã hết xăng rồi thì không làm gì nữa
        if (isOutOfFuel) return;

        // Chỉ trừ xăng khi xe đang di chuyển (vận tốc > 0.1)
        if (playerRb != null && playerRb.linearVelocity.magnitude > 0.1f)
        {
            currentFuel -= _fuelDrainSpeed * Time.deltaTime; // Trừ xăng theo thời gian thực
            currentFuel = Mathf.Clamp(currentFuel, 0, _maxFuelAmount); // Giữ trong khoảng hợp lệ
            UpdateUI(); // Cập nhật UI
        }

        // Nếu xăng cạn thì gọi Game Over
        if (currentFuel <= 0)
        {
            isOutOfFuel = true;
            uiManager.ShowGameOverPanel();
        }
    }

    // Hàm cập nhật hình ảnh UI mức xăng
    private void UpdateUI()
    {
        if (_fuelImage != null)
        {
            _fuelImage.fillAmount = currentFuel / _maxFuelAmount; // Tỉ lệ xăng
            _fuelImage.color = _fuelGradient.Evaluate(_fuelImage.fillAmount); // Cập nhật màu
        }
    }

    // Hàm cộng thêm xăng từ bên ngoài (vd: khi nhặt bình xăng)
    public void AddFuel(float amount)
    {
        currentFuel += amount;
        currentFuel = Mathf.Clamp(currentFuel, 0, _maxFuelAmount); // Đảm bảo không vượt quá mức
        UpdateUI();

        // Cho phép chạy tiếp nếu được nạp xăng lại
        isOutOfFuel = false;
    }
}
