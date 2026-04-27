
document.addEventListener("DOMContentLoaded", function () {
    const table = document.getElementById("taskTable");
    const filters = {};

    document.querySelectorAll('.filter-btn').forEach(btn => {
        const col = btn.getAttribute('data-col');
        btn.style.color = filters[col] ? '#007bff' : '#666';
        btn.addEventListener('click', function (e) {
            e.stopPropagation();
            const colIndex = this.getAttribute('data-col');
            const dropdown = this.nextElementSibling;

            // Đóng các cái khác
            document.querySelectorAll('.filter-dropdown').forEach(d => {
                if (d !== dropdown) d.style.display = 'none';
            });

            if (dropdown.style.display === 'block') {
                dropdown.style.display = 'none';
            } else {
                generateFilterOptions(colIndex, dropdown);

                // --- TÍNH TOÁN VỊ TRÍ FIXED ---
                const rect = this.getBoundingClientRect(); // Lấy vị trí của icon so với khung hình
                dropdown.style.display = 'block';

                // Đặt vị trí dropdown ngay dưới icon (cộng thêm khoảng cách 5px)
                dropdown.style.top = (rect.bottom + 5) + 'px';
                dropdown.style.left = rect.left + 'px';

                // Xử lý tràn màn hình bên phải
                const dropdownRect = dropdown.getBoundingClientRect();
                if (dropdownRect.right > window.innerWidth) {
                    dropdown.style.left = (window.innerWidth - dropdownRect.width - 10) + 'px';
                }
            }
        });
    });

    function generateFilterOptions(colIndex, dropdown) {
        // 1. Lấy dữ liệu từ các dòng đang hiển thị (do các cột khác đã lọc)
        const rows = Array.from(table.querySelectorAll('tr:not(.key-header):not(.add-child-row):not(.add-parent-row)'));
        const uniqueValues = new Set();

        rows.forEach(row => {
            let isVisibleByOtherFilters = true;
            for (let filterCol in filters) {
                if (filterCol != colIndex) {
                    const cell = row.cells[filterCol];
                    if (cell) {
                        const val = getCellValue(row, filterCol);
                        if (!filters[filterCol].includes(val)) {
                            isVisibleByOtherFilters = false;
                            break;
                        }
                    }
                }
            }
            if (isVisibleByOtherFilters) {
                const val = getCellValue(row, colIndex);
                if (val) uniqueValues.add(val);
            }
        });

        // 2. Tạo giao diện Dropdown
        let html = `
    <div style="padding: 10px; min-width: 250px;">
        <input type="text" class="filter-search-input form-control input-sm" placeholder="Tìm kiếm..." style="margin-bottom: 8px; height: 30px; font-size: 12px;">
        <div class="filter-list-container" style="max-height: 200px; overflow-y: auto; text-align: left;">
            <label style="display: block; font-weight: bold;">
                <input type="checkbox" class="select-all"> (Chọn tất cả kết quả)
            </label>
            <hr style="margin: 5px 0">
            <div class="checkbox-items">`;

        Array.from(uniqueValues).sort().forEach(val => {
            const isChecked = filters[colIndex] ? filters[colIndex].includes(val) : true;
            html += `
            <label class="item-label" style="display: block; font-weight: normal; margin-bottom: 3px;">
                <input type="checkbox" class="filter-item" value="${val}" ${isChecked ? 'checked' : ''}> ${val}
            </label>`;
        });

        html += `</div></div></div>
    <div style="border-top: 1px solid #ddd; padding: 8px; background: #f9f9f9; display: flex; justify-content: space-between;">
        <button class="btn btn-xs btn-primary btn-apply">Lọc</button>
        <button class="btn btn-xs btn-default btn-close">Đóng</button>
    </div>`;
        dropdown.innerHTML = html;
        // 3. Xử lý sự kiện trong Dropdown
        const searchInput = dropdown.querySelector('.filter-search-input');
        const selectAllChk = dropdown.querySelector('.select-all');
        const itemLabels = dropdown.querySelectorAll('.item-label');

        // Sự kiện SEARCH: Quan trọng nhất ở đây
        searchInput.addEventListener('input', function () {
            const searchText = this.value.toLowerCase();
            itemLabels.forEach(label => {
                const text = label.textContent.toLowerCase();
                const isMatch = text.includes(searchText);
                label.style.display = isMatch ? 'block' : 'none';

                // Nếu không khớp search thì BỎ TÍCH ngay lập tức
                if (!isMatch) {
                    label.querySelector('input').checked = false;
                }
            });
        });

        // Sự kiện CHỌN TẤT CẢ: Chỉ tích những gì đang hiện
        selectAllChk.addEventListener('change', function () {
            itemLabels.forEach(label => {
                if (label.style.display !== 'none') {
                    label.querySelector('input').checked = this.checked;
                }
            });
        });

        // Sự kiện NÚT LỌC: Thu thập dữ liệu
        dropdown.querySelector('.btn-apply').addEventListener('click', function () {
            // Chỉ lấy những cái ĐANG HIỆN và ĐƯỢC TÍCH
            const selected = Array.from(dropdown.querySelectorAll('.filter-item:checked'))
                .map(chk => chk.value);

            if (selected.length === 0 && searchInput.value !== "") {
                filters[colIndex] = ["__NONE__"];
            } else if (selected.length === uniqueValues.size || (selected.length === 0 && searchInput.value === "")) {
                delete filters[colIndex];
            } else {
                filters[colIndex] = selected;
            }

            applyFilters();
            dropdown.style.display = 'none';

            // Đổi màu icon để báo hiệu cột đang có lọc
            updateFilterIconStyle();
        });

        dropdown.querySelector('.btn-close').addEventListener('click', () => dropdown.style.display = 'none');
        setTimeout(() => searchInput.focus(), 10);
    }

    // Hàm bổ trợ lấy giá trị cell chuẩn
    function getCellValue(row, colIndex) {
        const cell = row.cells[colIndex];
        if (!cell) return "";
        const input = cell.querySelector('input');
        const select = cell.querySelector('select');
        return input ? input.value : (select ? select.options[select.selectedIndex].text : cell.textContent.trim());
    }

    // Hàm đổi màu icon khi có filter
    function updateFilterIconStyle() {
        document.querySelectorAll('.filter-btn').forEach(btn => {
            const col = btn.getAttribute('data-col');
            btn.style.color = filters[col] ? '#007bff' : '';
            btn.style.fontWeight = filters[col] ? 'bold' : 'normal';
        });
    }

    function applyFilters() {
        const allRows = Array.from(table.querySelectorAll('tr'));
        const hasActiveFilter = Object.keys(filters).length > 0;

        // Bước 1: Xác định trạng thái Khớp/Không Khớp cho TỪNG DÒNG MỘT
        // Chúng ta lưu vào một Map để truy xuất nhanh
        const rowStatus = new Map();
        allRows.forEach(row => {
            if (row.classList.contains('key-header') ||
                row.classList.contains('parent-row') ||
                row.classList.contains('child-row')) {
                rowStatus.set(row, isRowMatch(row));
            }
        });

        // Bước 2: Xử lý hiển thị dựa trên mối quan hệ Cha-Con
        let currentKey = null;
        let currentParent = null;

        allRows.forEach(row => {
            // 1. Nếu là KEY HEADER (Giai đoạn)
            if (row.classList.contains('key-header')) {
                currentKey = row;
                // Key hiện nếu: nó khớp filter HOẶC có bất kỳ con/cháu nào của nó khớp
                const hasVisibleDescendant = hasAnyMatchingDescendant(allRows, allRows.indexOf(row), 'key');
                row.style.display = (!hasActiveFilter || rowStatus.get(row) || hasVisibleDescendant) ? '' : 'none';
                return;
            }

            // 2. Nếu là PARENT ROW (Nhiệm vụ chính)
            if (row.classList.contains('parent-row')) {
                currentParent = row;
                // Parent hiện nếu: nó khớp filter HOẶC có con (Child) khớp HOẶC Key của nó khớp (hiện tất cả con)
                const parentMatch = rowStatus.get(row);
                const keyMatch = currentKey ? rowStatus.get(currentKey) : false;
                const hasVisibleChild = hasAnyMatchingDescendant(allRows, allRows.indexOf(row), 'parent');

                row.style.display = (!hasActiveFilter || keyMatch || parentMatch || hasVisibleChild) ? '' : 'none';
                return;
            }

            // 3. Nếu là CHILD ROW (Việc chi tiết)
            if (row.classList.contains('child-row')) {
                const childMatch = rowStatus.get(row);
                const parentMatch = currentParent ? rowStatus.get(currentParent) : false;
                const keyMatch = currentKey ? rowStatus.get(currentKey) : false;

                // Child hiện nếu: chính nó khớp HOẶC Parent nó khớp HOẶC Key nó khớp
                row.style.display = (!hasActiveFilter || keyMatch || parentMatch || childMatch) ? '' : 'none';
                return;
            }

            // 4. Xử lý các dòng nút "Thêm" (+ Add)
            if (row.classList.contains('add-child-row')) {
                // Nút thêm con chỉ hiện khi không lọc và Parent đang hiện
                row.style.display = (!hasActiveFilter && currentParent && currentParent.style.display === '') ? '' : 'none';
            }
            if (row.classList.contains('add-parent-row')) {
                // Nút thêm parent chỉ hiện khi không lọc và Key đang hiện
                row.style.display = (!hasActiveFilter && currentKey && currentKey.style.display === '') ? '' : 'none';
            }
        });

        updateFilterIconStyle();
    }

    // Hàm bổ trợ: Kiểm tra xem dưới một dòng Cha có bất kỳ dòng con nào khớp filter không
    function hasAnyMatchingDescendant(allRows, startIndex, type) {
        for (let i = startIndex + 1; i < allRows.length; i++) {
            const row = allRows[i];
            if (type === 'key' && row.classList.contains('key-header')) break;
            if (type === 'parent' && (row.classList.contains('parent-row') || row.classList.contains('key-header'))) break;

            // Nếu tìm thấy một dòng con hoặc cháu khớp filter
            const cellMatch = (row.classList.contains('parent-row') || row.classList.contains('child-row'))
                ? isRowMatch(row) : false;
            if (cellMatch) return true;
        }
        return false;
    }

    function isRowMatch(row) {
        if (Object.keys(filters).length === 0) return true;

        for (let colIndex in filters) {
            const cell = row.cells[colIndex];
            if (!cell) continue;

            let val = "";
            const input = cell.querySelector('input');
            const select = cell.querySelector('select');

            if (input) val = input.value;
            else if (select) val = select.options[select.selectedIndex].text;
            else {
                val = cell.textContent.trim().split('\n')[0].split('(')[0].trim();
            }
            if (!filters[colIndex].includes(val)) return false;
        }
        return true;
    }

    document.addEventListener('click', function (e) {
        if (!e.target.closest('.filter-btn') && !e.target.closest('.filter-dropdown')) {
            document.querySelectorAll('.filter-dropdown').forEach(d => d.style.display = 'none');
        }
    });
});
