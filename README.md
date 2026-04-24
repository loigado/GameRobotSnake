# 🤖 RoBot Rắn Và Thế Giới Huyền Bí (Snake Robot & The Mysterious World)

<img width="1580" height="894" alt="image" src="https://github.com/user-attachments/assets/45bc5215-4180-4e80-ace9-1750081131e3" />


> **"RoBot Rắn Và Thế Giới Huyền Bí"** là một dự án game 2D Action-Platformer được xây dựng bằng Unity. Người chơi sẽ điều khiển một chú Robot chiến đấu và khám phá hành tinh lạ đầy rẫy hiểm nguy từ quái vật và bẫy rập môi trường. Dự án được chính thức hoàn thiện và khai mở vào ngày 24.04.2026.

---

## 🎮 Gameplay Showcase

| Hệ thống Chiến đấu & Dash | Boss Fight & Cơ chế Khiên |
|:---:|:---:|
| <img width="192" height="108" alt="videoAttack" src="https://github.com/user-attachments/assets/c7875f93-9ef1-44fc-bff6-90fac8604c07" />| <img width="192" height="108" alt="summonvideo" src="https://github.com/user-attachments/assets/a259f05e-af09-4be4-b01a-fec9139e7e7d" />|
| <img width="192" height="108" alt="Dashvideo" src="https://github.com/user-attachments/assets/8004e298-57d8-4151-a46c-dc21a42de23b" />|  <img width="192" height="108" alt="shieldVideo" src="https://github.com/user-attachments/assets/0bc0b2bc-974e-442e-9367-0446f80c7db2" />|
||<img width="192" height="108" alt="bossAttackVideo" src="https://github.com/user-attachments/assets/1c4ba75b-1765-410b-9f2f-67b57ced9958" />|

---

## 🚀 Tính năng Kỹ thuật Nổi bật (Technical Core)

Dự án tập trung vào việc xây dựng một kiến trúc mã nguồn sạch (Clean Code) và tối ưu hóa hiệu năng:

* **Tối ưu hóa bằng Object Pooling:** Sử dụng `PoolManager` để quản lý toàn bộ hệ thống đạn (`BossSpell`), giúp loại bỏ tình trạng lag khi xả đạn liên tục bằng cách tái sử dụng Object thay vì khởi tạo mới.
* **Hệ thống AI Đa dạng:** * **Quái thường:** Có khả năng tuần tra thông minh (`EnemyPatrol`), tự động nhận diện vách núi để quay đầu.
    * **Boss Evil Wizard:** AI đa giai đoạn (Multi-phase), có khả năng triệu hồi đệ tử, bật khiên bảo vệ (`Shield Mode`) và trạng thái nổi điên (`Enrage`) khi thấp máu.
* **Cơ chế Dash & I-Frames:** Nhân vật có khả năng lướt né đòn với khung hình vô địch (Invincibility), đi kèm hiệu ứng bóng mờ (`Ghost Trail`) được tạo trực tiếp bằng thuật toán code để tiết kiệm tài nguyên.
* **Thiết kế Level Logic:** * **Abyss Teleport:** Tự động tối màn hình và dịch chuyển người chơi khi rơi xuống vực để tạo cảm giác liền mạch.
    * **Bẫy & Môi trường:** Hệ thống nền tảng tự sập (`FallingPlatform`), bẫy rơi tự động (`FallingTrap`) và vùng nước tử thần (`WaterDeadZone`).
* **Game Feel & UX:** Tích hợp `GameFeelManager` để xử lý rung màn hình (`Camera Shake`) và khựng hình (`Hit-stop`) khi va chạm, kết hợp sát thương nhảy số (`Floating Text`) để tăng trải nghiệm thị giác.

---

## 💻 Công nghệ Sử dụng (Tech Stack)

* **Engine:** Unity 2022/2026 (C#).
* **Kiến trúc:** Singleton Pattern, Observer Pattern (Event-driven Health system), Component-based AI.
* **Dữ liệu:** Sử dụng **Scriptable Objects** để quản lý thông tin vật phẩm (`ItemData`), giúp dễ dàng mở rộng nội dung game mà không cần thay đổi code.
* **UI/UX:** Hệ thống âm lượng sử dụng **AudioMixer** kết hợp thuật toán Logarithmic để điều chỉnh âm thanh chuẩn xác.

---

## ⚙️ Hướng dẫn Cài đặt (Installation)

1.  **Clone dự án:**
    ```bash
    git clone [https://github.com/loigado/GameRobotSnake.git](https://github.com/loigado/GameRobotSnake.git)
    ```
2.  **Mở bằng Unity Hub:** Chọn phiên bản Unity tương ứng và nhấn **Play** tại Scene `MainScene`.
3.  **Điều khiển:**
    * `A/D`: Di chuyển.
    * `Space`: Nhảy (Hỗ trợ Double Jump).
    * `J`: Tấn công cận chiến.
    * `Shift`: Lướt (Dash).
    * `Esc`: Tạm dừng (Pause Menu).

---

## 👨‍💻 Thông tin Tác giả

* **Tác giả:** Lê Tấn Lợi
* **Đơn vị:** Sinh viên FPT Polytechnic và Học viện Green Academy
* **Kỹ năng:** Unity Developer, Software Engineer (Spring Boot, Vue.js, C#).
* **Liên hệ:** loiletan04@gmail.com
