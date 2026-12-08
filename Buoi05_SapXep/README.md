# Buổi 05 – Sắp xếp
Họ tên: Đặng Thị Nhật Linh · MSV: 12425077

## Bài đã làm

### Chương 7: bài 1, 2
- Bài 1: Nhập danh sách sinh viên (tính điểm trung bình 3 môn) và sắp xếp giảm dần theo Điểm TB (Bubble Sort)
- Bài 2: Nhập danh sách sinh viên và sắp xếp tăng dần theo Họ tên (Insertion Sort)

### Phần 5 (5.3. Bài tập tự thực hành): bài 3, 4
- Bài 3: Nhập mảng số nguyên và sắp xếp tăng dần bằng Bubble Sort, Insertion Sort hoặc Selection Sort
- Bài 4: Quản lý sinh viên (Mã SV, Tên, Ngày sinh, Quê quán, Lớp, Điểm TB) và sắp xếp theo Tên, Mã SV tăng dần, Điểm TB giảm dần

## Cách chạy
```bash
dotnet run --project Buoi05_SapXep
```

## Kết quả chạy
```
=== Bai 1 - Chuong 7 ===
Nhap so sinh vien n: 2
Sinh vien thu 1:
  Ma SV: SV01
  Ho ten: Nguyen Van An
  Diem mon 1: 7
  Diem mon 2: 8
  Diem mon 3: 6
Sinh vien thu 2:
  Ma SV: SV02
  Ho ten: Tran Thi Binh
  Diem mon 1: 9
  Diem mon 2: 8
  Diem mon 3: 10
Danh sach sap xep theo diem trung binh giam dan:
SV02 | Tran Thi Binh | 9
SV01 | Nguyen Van An | 7

=== Bai 2 - Chuong 7 ===
Nhap so sinh vien n: 2
Sinh vien thu 1:
  Ma SV: SV01
  Ho ten: Tran Minh
  Diem mon 1: 8
  Diem mon 2: 8
  Diem mon 3: 8
Sinh vien thu 2:
  Ma SV: SV02
  Ho ten: Le An
  Diem mon 1: 7
  Diem mon 2: 8
  Diem mon 3: 9
Danh sach sap xep theo ho ten (A-Z):
SV02 | Le An | 8
SV01 | Tran Minh | 8

=== Bai 3 - Phan 5 ===
Nhap so phan tu n: 5
arr[0] = 9
arr[1] = 3
arr[2] = 7
arr[3] = 1
arr[4] = 5
Chon thuat toan (1. Bubble, 2. Insertion, 3. Selection): 3
Mang sau khi sap xep tang dan: 1 3 5 7 9

=== Bai 4 - Phan 5 ===

1. Nhap danh sach sinh vien
2. Hien thi danh sach
3. Sap xep theo Ten (alphabet)
4. Sap xep theo MaSV (tang dan)
5. Sap xep theo DiemTB (giam dan)
0. Thoat
Chon: 1
Nhap so sinh vien n: 2
Sinh vien thu 1:
  Ma SV: SV02
  Ten: Hung
  Ngay sinh: 12/05/2006
  Que quan: Hung Yen
  Lop: 124251
  Diem TB: 7.5
Sinh vien thu 2:
  Ma SV: SV01
  Ten: An
  Ngay sinh: 20/08/2006
  Que quan: Ha Noi
  Lop: 124251
  Diem TB: 8.6

1. Nhap danh sach sinh vien
2. Hien thi danh sach
3. Sap xep theo Ten (alphabet)
4. Sap xep theo MaSV (tang dan)
5. Sap xep theo DiemTB (giam dan)
0. Thoat
Chon: 3
Da sap xep xong:
MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB
SV01 | An | 20/08/2006 | Ha Noi | 124251 | 8.6
SV02 | Hung | 12/05/2006 | Hung Yen | 124251 | 7.5

1. Nhap danh sach sinh vien
2. Hien thi danh sach
3. Sap xep theo Ten (alphabet)
4. Sap xep theo MaSV (tang dan)
5. Sap xep theo DiemTB (giam dan)
0. Thoat
Chon: 5
Da sap xep xong:
MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB
SV01 | An | 20/08/2006 | Ha Noi | 124251 | 8.6
SV02 | Hung | 12/05/2006 | Hung Yen | 124251 | 7.5

1. Nhap danh sach sinh vien
2. Hien thi danh sach
3. Sap xep theo Ten (alphabet)
4. Sap xep theo MaSV (tang dan)
5. Sap xep theo DiemTB (giam dan)
0. Thoat
Chon: 0
```
````[cite: 1, 2]



