# ĐÁNH GIÁ THIẾT KẾ LAYOUT IN HỢP ĐỒNG (PRINT.CSHTML VS. FILE WORD MẪU)
*Tài liệu phân tích chi tiết từng khung giấy, tab, khoảng trắng và ký tự để đạt độ tương đồng 100% khi in.*

---

## 1. Tổng quan cơ chế hiển thị hiện tại
Trang [Print.cshtml](file:///d:/SystemCorevs2/PTE01/Views/HDLD/Print.cshtml) đang sử dụng thư viện **`docx-preview.js`** để đọc trực tiếp file `.docx` từ máy chủ (được tạo động từ phương thức `GetWordFile` trong [HDLDController.cs](file:///d:/SystemCorevs2/PTE01/Controllers/HDLDController.cs)) và chuyển đổi nó thành HTML trong trình duyệt để người dùng xem trước và in.

> [!NOTE]
> Mặc dù phương pháp này giúp giữ nguyên nội dung cập nhật từ Word mẫu, việc dựng hình (render) từ cấu trúc XML của Word (`word/document.xml`) sang HTML/CSS gặp nhiều giới hạn kỹ thuật do sự khác biệt giữa công cụ dựng hình của **Microsoft Word (Page-based)** và **Trình duyệt Web (Flow-based)**.

---

## 2. Bảng đối chiếu chi tiết & Phân tích các lỗi lệch Layout

| Thành phần | Hành vi trong file Word mẫu | Kết quả render qua `docx-preview.js` | Nguyên nhân & Lỗi phát sinh |
| :--- | :--- | :--- | :--- |
| **1. Khung giấy & Lề (Page Margins)** | Định dạng chuẩn A4 (210x297mm). Lề chuẩn: Top: 2cm, Bottom: 2cm, Left: 3cm, Right: 1.5cm. | Phụ thuộc vào tùy chọn thiết lập máy in của người dùng và CSS `@media print`. | **Lệch lề đôi (Double Margin):** Trình duyệt mặc định tự thêm lề ~1cm khi in nếu chọn "Margins: Default", đè lên lề `padding` đã có của `section.docx` gây co chữ, đẩy nội dung xuống trang thứ 3. |
| **2. Căn lề phím Tab (Tab Stops)** | Phím Tab nhảy đến vị trí cố định trên thước đo (ví dụ: `pos="3600"` ~ 6.35cm từ lề trái) để căn hàng các dấu `:` hoặc mục `Quốc tịch`. | Được chuyển thành phần tử `<span class="docx-tab">` với chiều rộng ước lượng bằng flexbox/grid. | **Lệch cột ký tự:** Do font-family và độ rộng ký tự trên web khác Word, vị trí Tab ước lượng bị thừa/thiếu, đẩy các ký tự tiếp theo (như dấu `:`) rớt dòng hoặc lệch hàng dọc. |
| **3. Khoảng trắng liên tiếp** | Giữ nguyên chính xác số lượng khoảng trắng để căn lề thủ công. | Trình duyệt nén nhiều khoảng trắng liên tiếp thành 1 khoảng trắng duy nhất. | **Mất khoảng cách:** Các khoảng trống ngăn cách giữa các cột thông tin bị co lại làm chữ dính vào nhau. |
| **4. Dấu chấm lửng (`...`)** | Dùng dấu chấm nhập tay `................` để tạo dòng viết. | Render thành chuỗi ký tự chấm thông thường. | **Trôi dòng:** Nếu độ rộng màn hình/trang in nhỏ hơn một chút so với Word, các dấu chấm ở cuối hàng sẽ bị rớt xuống dòng tiếp theo làm hỏng định dạng đoạn văn. |
| **5. Phông chữ (Fonts & Kerning)** | Times New Roman chuẩn, khoảng cách chữ được tối ưu hóa bằng engine của Word. | Sử dụng font Times New Roman hệ thống hoặc fallback serif. | **Kerning không nhất quán:** Trình duyệt dựng phông chữ Times New Roman có khoảng cách ký tự thưa hơn Word, làm tăng tổng số dòng trên mỗi trang. |
| **6. Khung chữ ký cuối trang** | Đặt hai cột song song (Người lao động - Người sử dụng lao động) thẳng hàng tuyệt đối. | Render bằng cột nổi (floats) hoặc bảng không viền từ XML. | **Đè chữ ký:** Phần chữ ký bên phải (`<<nguoiky>>`) dễ bị dịch sang trái hoặc rớt xuống dưới nếu độ rộng trang bị bóp lại do lề in. |

---

## 3. Phân tích chi tiết mã nguồn XML gây lỗi trong file Word mẫu

Dưới đây là phân tích cấu trúc XML trong file mẫu Word (trích xuất từ [temp_inspect.txt](file:///d:/SystemCorevs2/PTE01/App_Data/uploads/HDLD/temp_inspect.txt)) cho thấy cách Word định nghĩa các thuộc tính mà trình duyệt không hiểu chính xác:

### 3.1. Lỗi căn lề Tab Stop (Vị trí dấu hai chấm `:` và `Quốc tịch`)
Đoạn mã XML của dòng thông tin Họ và tên:
```xml
<w:p w14:paraId="7C217576" ...>
  <w:pPr>
    <!-- Định nghĩa điểm dừng Tab tại vị trí 3600 dxa (~6.35 cm) -->
    <w:tabs>
      <w:tab w:val="left" w:pos="3600"/>
    </w:tabs>
    <w:jc w:val="both"/> <!-- Căn đều hai bên -->
  </w:pPr>
  
  <w:r><w:t>Và một bên là Ông/Bà</w:t></w:r>
  <w:r><w:tab/></w:r> <!-- Tab nhảy đến vị trí 3600 dxa -->
  <w:r><w:t>:</w:t></w:r> <!-- Dấu hai chấm đặt ở vị trí Tab -->
  <w:r><w:t xml:space="preserve"> </w:t></w:r>
  <w:r><w:t>«Họ_và_tên»</w:t></w:r>
  <w:r><w:tab/></w:r> <!-- Tab tiếp theo để đẩy Quốc tịch sang phải -->
  <w:r><w:t>Quốc tịch: Việt Nam</w:t></w:r>
</w:p>
```

> [!WARNING]
> **Điểm lỗi:** Trình duyệt không có khái niệm thước đo cơ học (ruler) như MS Word. Khi `docx-preview.js` chuyển đổi thẻ `<w:tab/>` thứ hai để căn lề cho chữ "Quốc tịch: Việt Nam", nó không thể tính toán chính xác khoảng không còn lại của dòng. Trình duyệt sẽ render tab này dưới dạng một thẻ inline-block có chiều rộng cố định, dẫn đến chữ "Quốc tịch" bị đẩy quá giới hạn biên phải và rớt xuống dòng dưới.

---

## 4. Các giải pháp khắc phục triệt để

Để thiết kế giống file Word mẫu nhất từng khung giấy, từng tab, khoảng trắng và ký tự, chúng ta có 3 hướng giải quyết dưới đây. 

### GIẢI PHÁP 1: Tối ưu hóa CSS Print và docx-preview.js (Giữ nguyên cơ chế hiện tại)
Nếu vẫn muốn sử dụng `docx-preview.js` để tiện cho việc cập nhật file mẫu từ phòng nhân sự, chúng ta phải bổ sung CSS đè (override) để ép trình duyệt render chính xác.

1. **Khắc phục lỗi mất khoảng trắng liên tiếp:**
   Thêm CSS đè vào `Print.cshtml` để ép các phần tử text trong Word giữ nguyên khoảng trắng và ngắt dòng tự nhiên:
   ```css
   .docx-wrapper * {
       white-space: pre-wrap !important; /* Giữ nguyên toàn bộ khoảng trắng gốc của Word */
       word-break: break-word !important;
   }
   ```

2. **Ép lề trang in chuẩn (CSS Paged Media):**
   Thay đổi `@media print` để kiểm soát chặt lề trang vật lý và triệt tiêu lề mặc định của trình duyệt:
   ```css
   @media print {
       @page {
           size: A4 portrait;
           margin: 20mm 15mm 20mm 30mm !important; /* Lề trên-phải-dưới-trái khớp Word */
       }
       body {
           margin: 0 !important;
           padding: 0 !important;
       }
       .docx-wrapper {
           padding: 0 !important;
           background: none !important;
       }
       .docx-wrapper > section.docx {
           margin: 0 !important;
           padding: 0 !important; /* Xóa padding nội bộ để tránh nhân đôi lề */
           box-shadow: none !important;
           border: none !important;
           width: 100% !important;
           height: auto !important;
       }
   }
   ```

3. **Hướng dẫn người dùng khi nhấn Ctrl+P:**
   Để bản in đạt tỷ lệ 1:1, bắt buộc phải hướng dẫn người dùng cấu hình hộp thoại in của Chrome/Edge như sau:
   - **Khổ giấy (Paper size):** A4
   - **Lề (Margins):** Chọn **Không có (None)**
   - **Tỷ lệ (Scale):** Chọn **100% (Default)**
   - **Tùy chọn khác:** Tích chọn **Đồ họa nền (Background graphics)**

---

### GIẢI PHÁP 2: Chuyển đổi sang Template HTML/CSS thuần (Khuyên dùng cho độ chính xác cao nhất)
Thay vì cố gắng dịch một cấu trúc XML phức tạp từ Word sang HTML bằng JS ở client, chúng ta thiết kế một trang View HTML tĩnh khớp 100% cấu trúc của hợp đồng.

* **Ưu điểm:** Canh chỉnh được từng pixel, từng tab bằng CSS Grid/Flexbox chuẩn của web, không bao giờ bị lệch hay rớt dòng bất kể trình duyệt nào.
* **Cách thực hiện:** 
  1. Tạo cấu trúc các thẻ Div đại diện cho khung giấy A4 với kích thước cố định:
     ```css
     .a4-page {
         width: 210mm;
         height: 297mm;
         padding: 20mm 15mm 20mm 30mm;
         box-sizing: border-box;
         position: relative;
         font-family: "Times New Roman", Times, serif;
         font-size: 13pt;
         line-height: 1.5;
         background: #fff;
     }
     ```
  2. Sử dụng Flexbox để thiết kế các dòng thông tin có điểm dừng Tab (ví dụ: Họ tên và Quốc tịch nằm chung một hàng ngang phân bố đều):
     ```html
     <div class="info-row">
         <span class="label">Và một bên là Ông/Bà</span>
         <span class="colon">:</span>
         <span class="value bold">@Model.HoTen</span>
         <span class="spacer"></span>
         <span class="label-right">Quốc tịch</span>
         <span class="colon">:</span>
         <span class="value">Việt Nam</span>
     </div>
     ```
     CSS tương ứng:
     ```css
     .info-row {
         display: flex;
         align-items: baseline;
     }
     .info-row .spacer {
         flex-grow: 1; /* Tự động giãn cách đẩy phần sau về biên phải */
         min-width: 20px;
     }
     ```

---

### GIẢI PHÁP 3: Render và xuất file PDF trực tiếp từ Server (Độ chính xác 100% Word)
Giải pháp này giải quyết triệt để vấn đề bằng cách thực hiện trộn dữ liệu vào file `.docx` ở server (đã làm trong `GetWordFile`), sau đó sử dụng một công cụ chuyển đổi tài liệu ở Backend để xuất ra file `.pdf` chất lượng cao và hiển thị file PDF đó trực tiếp trên thẻ `<iframe src="...#zoom=100">` hoặc nhúng thư viện PDF.js để in.

* **Công cụ sử dụng:** Các thư viện chuyên dụng như **Aspose.Words for .NET**, **Spire.Doc**, hoặc công cụ mã nguồn mở **LibreOffice CLI / headless** chạy ngầm trên server.
* **Cách hoạt động:**
  1. Server nhận request in hợp đồng.
  2. Server trộn dữ liệu vào file `.docx` mẫu (giống cách làm hiện tại).
  3. Server gọi lệnh biên dịch file `.docx` đó thành `.pdf` (giữ nguyên 100% định dạng khung giấy, tab stop của Word).
  4. Server trả về luồng dữ liệu PDF (`application/pdf`).
  5. Trang [Print.cshtml](file:///d:/SystemCorevs2/PTE01/Views/HDLD/Print.cshtml) chỉ cần một khung nhúng PDF chuẩn. Người dùng nhấn in từ trình đọc PDF sẽ giống tuyệt đối file Word mở cục bộ.

---

## 5. Kế hoạch thực hiện đề xuất

Để giúp anh/chị kiểm tra các lỗi cụ thể ngay trên phiên bản hiện tại trước khi quyết định thay đổi kiến trúc hiển thị, chúng tôi đề xuất thực hiện các bước sau:

* **Bước 1:** Cập nhật các luật CSS trong trang [Print.cshtml](file:///d:/SystemCorevs2/PTE01/Views/HDLD/Print.cshtml) để tối ưu hóa khoảng trắng (`white-space: pre-wrap`) và cấu hình lại lề trang in vật lý chuẩn.
* **Bước 2:** Hướng dẫn cấu hình hộp thoại in của trình duyệt (Margins = None) để kiểm tra xem layout đã khít dòng và không bị đẩy trang hay chưa.
* **Bước 3 (Nếu bước 1&2 vẫn chưa đạt yêu cầu):** Chuyển đổi mã nguồn hiển thị của hợp đồng sang dạng HTML Template thuần để kiểm soát tuyệt đối từng khoảng cách.
