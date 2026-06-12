# Markdown Viewer

Giải pháp xem và xem trước (preview) tệp tin Markdown (.md) đa nền tảng, gọn nhẹ và tối giản, bao gồm hai phiên bản chính: **Web Application (tĩnh)** và **Desktop Application (WPF)**.

---

## 📂 Danh mục dự án (Project Structure)

Thư mục này bao gồm 2 dự án độc lập:

1. **`webapp`**: 
   - Web application tĩnh chạy trực tiếp trên trình duyệt bằng HTML5, TailwindCSS (CDN), và JavaScript thuần.
   - Hỗ trợ xem trực quan (preview) tệp tin `.md` qua tính năng kéo thả (drag & drop) hoặc chọn file trực tiếp.
2. **`desktop-wpf`**: 
   - Ứng dụng Desktop chạy trên Windows được xây dựng bằng C# và WPF (.NET 9), không sử dụng bất kỳ thư viện bên thứ ba nào (nhằm tối ưu hóa hiệu năng và dung lượng).
   - Đọc tệp tin Markdown cục bộ và kết xuất đồ họa (render) giao diện trực tiếp bằng `FlowDocument`.

---

## 🌐 1. Web Application (`webapp`)

Phiên bản webapp tĩnh giúp mở và xem trước nội dung Markdown nhanh chóng mà không cần cài đặt.

### 🚀 Cách chạy
Mở trực tiếp tệp tin sau bằng bất kỳ trình duyệt web nào (Chrome, Edge, Firefox, Safari):
```text
webapp/index.html
```

> [!NOTE]
> Tailwind CSS và Google Fonts được tích hợp thông qua các dịch vụ CDN công cộng. Nếu muốn chạy ở chế độ ngoại tuyến hoàn toàn (offline mode), bạn có thể thay thế liên kết CDN bằng tệp CSS cục bộ đã được biên dịch sẵn.

---

## 💻 2. Desktop Application (`desktop-wpf`)

Ứng dụng native gọn nhẹ dành riêng cho hệ điều hành Windows, hỗ trợ xem nhanh file Markdown cục bộ.

### 📋 Yêu cầu hệ thống
* Hệ điều hành: Windows 10/11
* Môi trường phát triển: **.NET SDK 9** trở lên.

### 🚀 Chạy ứng dụng ở chế độ phát triển (Development)
Di chuyển vào thư mục dự án và thực thi lệnh khởi chạy:
```powershell
cd desktop-wpf
dotnet run
```

### 📦 Biên dịch bản Release (Publish)
Để build bản phân phối chính thức dưới dạng một file thực thi duy nhất (Single File Executable):
```powershell
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true
```

---

## 🛠️ 3. Quy trình tạo bộ cài đặt (Installer Build)

Bộ cài đặt tự động (Installer) cho phiên bản Desktop đã được đóng gói sẵn tại đường dẫn:
```text
desktop-wpf/installer/output/MarkdownViewerSetup.exe
```

Nếu bạn thay đổi mã nguồn và muốn đóng gói lại bộ cài đặt mới, hãy chạy kịch bản PowerShell sau:
```powershell
cd desktop-wpf
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\installer\Build-Installer.ps1
```

### ✨ Tích hợp hệ thống sau khi cài đặt (Integration)
Sau khi quá trình cài đặt hoàn tất:
1. Ứng dụng **Markdown Viewer** sẽ xuất hiện trong **Start Menu** của Windows.
2. Hệ thống sẽ tích hợp ứng dụng vào menu ngữ cảnh chuột phải của file:
   ```text
   Click chuột phải vào tệp .md -> Open with -> Markdown Viewer
   ```
